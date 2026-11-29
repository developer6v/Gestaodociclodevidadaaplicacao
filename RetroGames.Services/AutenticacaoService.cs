using Microsoft.AspNetCore.Identity;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public interface IAutenticacaoService
{
    Task<Usuario?> AutenticarAsync(string email, string senha);
    Task GarantirAdministradorInicialAsync(string email, string senha);
    Task<Usuario> CadastrarClienteAsync(string nome, string email, string senha);
}

// Login, administrador inicial e cadastro de cliente (C01). A senha nunca é guardada:
// só o hash gerado pelo PasswordHasher (RS04).
public class AutenticacaoService : IAutenticacaoService
{
    private readonly IRepositorySet _repositorio;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public AutenticacaoService(IRepositorySet repositorio, IPasswordHasher<Usuario> passwordHasher)
    {
        _repositorio = repositorio;
        _passwordHasher = passwordHasher;
    }

    // Devolve o usuário, ou nulo. E-mail inexistente, senha errada e usuário inativo
    // dão o mesmo resultado, para não revelar qual deles aconteceu.
    public async Task<Usuario?> AutenticarAsync(string email, string senha)
    {
        var usuario = await _repositorio.Usuario.BuscarPorEmailAsync(NormalizarEmail(email));
        if (usuario is null || !usuario.Ativo)
        {
            return null;
        }

        var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, senha);
        return resultado == PasswordVerificationResult.Failed ? null : usuario;
    }

    // Cria o administrador na primeira subida da API. Se já existe algum, não faz nada.
    public async Task GarantirAdministradorInicialAsync(string email, string senha)
    {
        if (await _repositorio.Usuario.ExisteComPerfilAsync(PerfilIds.Administrador))
        {
            return;
        }

        var administrador = new Usuario
        {
            Nome = "Administrador",
            Email = NormalizarEmail(email),
            Ativo = true,
            DataCadastro = DateTime.UtcNow,
            IdPerfil = PerfilIds.Administrador,
        };
        administrador.SenhaHash = _passwordHasher.HashPassword(administrador, senha);

        await _repositorio.Usuario.InserirAsync(administrador);
    }

    // C01: cria um usuário ativo, com perfil Cliente e a senha em hash.
    public async Task<Usuario> CadastrarClienteAsync(string nome, string email, string senha)
    {
        email = NormalizarEmail(email);

        if (await _repositorio.Usuario.BuscarPorEmailAsync(email) is not null)
        {
            throw new BusinessRuleException(BusinessErrors.EMAIL_JA_CADASTRADO);
        }

        var cliente = new Usuario
        {
            Nome = nome.Trim(),
            Email = email,
            Ativo = true,
            DataCadastro = DateTime.UtcNow,
            IdPerfil = PerfilIds.Cliente,
        };
        cliente.SenhaHash = _passwordHasher.HashPassword(cliente, senha);

        try
        {
            cliente.Id = await _repositorio.Usuario.InserirAsync(cliente);
        }
        catch (RegistroDuplicadoException)
        {
            // Dois cadastros ao mesmo tempo com o mesmo e-mail: o UNIQUE do banco recusou o segundo.
            throw new BusinessRuleException(BusinessErrors.EMAIL_JA_CADASTRADO);
        }

        return cliente;
    }

    private static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();
}
