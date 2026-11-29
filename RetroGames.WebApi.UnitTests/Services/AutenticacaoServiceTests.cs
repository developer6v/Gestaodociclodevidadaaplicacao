using Microsoft.AspNetCore.Identity;
using Moq;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

// Testes unitários do AutenticacaoService: login e cadastro de cliente (C01).
// O PasswordHasher é o de verdade (não acessa banco); só o Repository é simulado.
public class AutenticacaoServiceTests
{
    private const string Senha = "Senha1234";

    private readonly Mock<IUsuarioRepository> _usuarioRepository = new();
    private readonly Mock<IRepositorySet> _repositorio = new();
    private readonly PasswordHasher<Usuario> _passwordHasher = new();

    public AutenticacaoServiceTests()
    {
        _repositorio.Setup(r => r.Usuario).Returns(_usuarioRepository.Object);
    }

    private AutenticacaoService CriarService() => new(_repositorio.Object, _passwordHasher);

    private Usuario UsuarioGravado(bool ativo = true)
    {
        var usuario = new Usuario { Id = 5, Nome = "Ana", Email = "ana@exemplo.com", Ativo = ativo, IdPerfil = PerfilIds.Cliente };
        usuario.SenhaHash = _passwordHasher.HashPassword(usuario, Senha);
        return usuario;
    }

    [Fact]
    public async Task CadastrarCliente_EmailLivre_CriaUsuarioAtivoComPerfilClienteESenhaEmHash()
    {
        // Arrange (caminho que dá certo)
        _usuarioRepository.Setup(r => r.BuscarPorEmailAsync("ana@exemplo.com")).ReturnsAsync((Usuario?)null);
        _usuarioRepository.Setup(r => r.InserirAsync(It.IsAny<Usuario>())).ReturnsAsync(5);
        var service = CriarService();

        // Act: nome e e-mail chegam com espaços e maiúsculas.
        var cliente = await service.CadastrarClienteAsync("  Ana  ", " Ana@Exemplo.com ", Senha);

        // Assert
        Assert.Equal(5, cliente.Id);
        Assert.Equal("Ana", cliente.Nome);
        Assert.Equal("ana@exemplo.com", cliente.Email);
        Assert.True(cliente.Ativo);
        Assert.Equal(PerfilIds.Cliente, cliente.IdPerfil);
        Assert.NotEqual(Senha, cliente.SenhaHash); // RS04: só o hash é guardado
        Assert.NotEqual(PasswordVerificationResult.Failed,
            _passwordHasher.VerifyHashedPassword(cliente, cliente.SenhaHash, Senha));
    }

    [Fact]
    public async Task CadastrarCliente_EmailJaCadastrado_LancaEmailJaCadastradoENaoGrava()
    {
        // Arrange
        _usuarioRepository.Setup(r => r.BuscarPorEmailAsync("ana@exemplo.com")).ReturnsAsync(UsuarioGravado());
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CadastrarClienteAsync("Ana", "ana@exemplo.com", Senha));

        // Assert
        Assert.Equal(BusinessErrors.EMAIL_JA_CADASTRADO, excecao.Erro);
        _usuarioRepository.Verify(r => r.InserirAsync(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task CadastrarCliente_RepositoryLancaRegistroDuplicado_LancaEmailJaCadastrado()
    {
        // Arrange: dois cadastros ao mesmo tempo com o mesmo e-mail.
        _usuarioRepository.Setup(r => r.BuscarPorEmailAsync("ana@exemplo.com")).ReturnsAsync((Usuario?)null);
        _usuarioRepository.Setup(r => r.InserirAsync(It.IsAny<Usuario>())).ThrowsAsync(new RegistroDuplicadoException());
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CadastrarClienteAsync("Ana", "ana@exemplo.com", Senha));

        // Assert
        Assert.Equal(BusinessErrors.EMAIL_JA_CADASTRADO, excecao.Erro);
    }

    [Fact]
    public async Task Autenticar_CredenciaisCorretas_DevolveOUsuario()
    {
        // Arrange
        _usuarioRepository.Setup(r => r.BuscarPorEmailAsync("ana@exemplo.com")).ReturnsAsync(UsuarioGravado());
        var service = CriarService();

        // Act
        var usuario = await service.AutenticarAsync("ana@exemplo.com", Senha);

        // Assert
        Assert.NotNull(usuario);
        Assert.Equal(5, usuario.Id);
    }

    [Fact]
    public async Task Autenticar_SenhaErrada_DevolveNulo()
    {
        // Arrange
        _usuarioRepository.Setup(r => r.BuscarPorEmailAsync("ana@exemplo.com")).ReturnsAsync(UsuarioGravado());
        var service = CriarService();

        // Act
        var usuario = await service.AutenticarAsync("ana@exemplo.com", "SenhaErrada1");

        // Assert
        Assert.Null(usuario);
    }

    [Fact]
    public async Task Autenticar_EmailInexistente_DevolveNulo()
    {
        // Arrange
        _usuarioRepository.Setup(r => r.BuscarPorEmailAsync(It.IsAny<string>())).ReturnsAsync((Usuario?)null);
        var service = CriarService();

        // Act
        var usuario = await service.AutenticarAsync("ninguem@exemplo.com", Senha);

        // Assert
        Assert.Null(usuario);
    }

    [Fact]
    public async Task Autenticar_UsuarioInativo_DevolveNulo()
    {
        // Arrange
        _usuarioRepository.Setup(r => r.BuscarPorEmailAsync("ana@exemplo.com")).ReturnsAsync(UsuarioGravado(ativo: false));
        var service = CriarService();

        // Act
        var usuario = await service.AutenticarAsync("ana@exemplo.com", Senha);

        // Assert
        Assert.Null(usuario);
    }

    [Fact]
    public async Task GarantirAdministradorInicial_JaExisteAdministrador_NaoCriaOutro()
    {
        // Arrange
        _usuarioRepository.Setup(r => r.ExisteComPerfilAsync(PerfilIds.Administrador)).ReturnsAsync(true);
        var service = CriarService();

        // Act
        await service.GarantirAdministradorInicialAsync("admin@retrogames.com", Senha);

        // Assert
        _usuarioRepository.Verify(r => r.InserirAsync(It.IsAny<Usuario>()), Times.Never);
    }
}
