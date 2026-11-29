using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

// Testes unitários do PlataformaService. O Repository é um mock: nenhum teste usa o banco.
public class PlataformaServiceTests
{
    private readonly Mock<IPlataformaRepository> _plataformaRepository = new();
    private readonly Mock<IRepositorySet> _repositorio = new();

    public PlataformaServiceTests()
    {
        _repositorio.Setup(repositorio => repositorio.Plataforma).Returns(_plataformaRepository.Object);
    }

    private PlataformaService CriarService() => new(_repositorio.Object);

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaNaoEncontrada()
    {
        // Arrange
        _plataformaRepository.Setup(r => r.BuscarPorIdAsync(99)).ReturnsAsync((Plataforma?)null);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.BuscarPorIdAsync(99));

        // Assert
        Assert.Equal(BusinessErrors.PLATAFORMA_NAO_ENCONTRADA, excecao.Erro);
    }

    [Fact]
    public async Task Inserir_NomeJaCadastrado_LancaNomeDuplicadoENaoGrava()
    {
        // Arrange (RN01)
        _plataformaRepository.Setup(r => r.ExisteComNomeAsync("Super Nintendo", null)).ReturnsAsync(true);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.InserirAsync(new Plataforma { Nome = "Super Nintendo", Fabricante = "Nintendo" }));

        // Assert
        Assert.Equal(BusinessErrors.PLATAFORMA_NOME_DUPLICADO, excecao.Erro);
        _plataformaRepository.Verify(r => r.InserirAsync(It.IsAny<Plataforma>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_RepositoryLancaRegistroDuplicado_LancaNomeDuplicado()
    {
        // Arrange: duas gravações ao mesmo tempo passaram pela conferência e o UNIQUE recusou a segunda.
        _plataformaRepository.Setup(r => r.ExisteComNomeAsync("Dreamcast", null)).ReturnsAsync(false);
        _plataformaRepository.Setup(r => r.InserirAsync(It.IsAny<Plataforma>()))
            .ThrowsAsync(new RegistroDuplicadoException());
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.InserirAsync(new Plataforma { Nome = "Dreamcast", Fabricante = "Sega" }));

        // Assert
        Assert.Equal(BusinessErrors.PLATAFORMA_NOME_DUPLICADO, excecao.Erro);
    }

    [Fact]
    public async Task Inserir_NomeLivre_DevolvePlataformaComIdGerado()
    {
        // Arrange (caminho que dá certo)
        _plataformaRepository.Setup(r => r.ExisteComNomeAsync("Dreamcast", null)).ReturnsAsync(false);
        _plataformaRepository.Setup(r => r.InserirAsync(It.IsAny<Plataforma>())).ReturnsAsync(7);
        var service = CriarService();

        // Act: o nome chega com espaços no início e no fim.
        var criada = await service.InserirAsync(new Plataforma { Nome = "  Dreamcast  ", Fabricante = "Sega" });

        // Assert
        Assert.Equal(7, criada.Id);
        Assert.Equal("Dreamcast", criada.Nome);
    }

    [Fact]
    public async Task Alterar_MantendoOProprioNome_GravaAlteracao()
    {
        // Arrange: a conferência ignora a própria plataforma (id 3).
        var plataforma = new Plataforma { Id = 3, Nome = "PlayStation", Fabricante = "Sony", AnoLancamento = 1994 };
        _plataformaRepository.Setup(r => r.BuscarPorIdAsync(3)).ReturnsAsync(plataforma);
        _plataformaRepository.Setup(r => r.ExisteComNomeAsync("PlayStation", 3)).ReturnsAsync(false);
        var service = CriarService();

        // Act
        await service.AlterarAsync(plataforma);

        // Assert
        _plataformaRepository.Verify(r => r.AlterarAsync(plataforma), Times.Once);
    }

    [Fact]
    public async Task Excluir_PlataformaComJogos_LancaPossuiJogosENaoExclui()
    {
        // Arrange (RN02)
        _plataformaRepository.Setup(r => r.BuscarPorIdAsync(1)).ReturnsAsync(new Plataforma { Id = 1 });
        _plataformaRepository.Setup(r => r.PossuiJogosAsync(1)).ReturnsAsync(true);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.ExcluirAsync(1));

        // Assert
        Assert.Equal(BusinessErrors.PLATAFORMA_POSSUI_JOGOS, excecao.Erro);
        _plataformaRepository.Verify(r => r.ExcluirAsync(It.IsAny<int>()), Times.Never);
    }
}
