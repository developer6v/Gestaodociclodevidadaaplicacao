using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Extensions;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController : ControllerBase
{
    private readonly IAutenticacaoService _autenticacaoService;

    public AutenticacaoController(IAutenticacaoService autenticacaoService)
    {
        _autenticacaoService = autenticacaoService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestApiModel request)
    {
        var usuario = await _autenticacaoService.AutenticarAsync(request.Email, request.Senha);
        if (usuario is null)
        {
            return Unauthorized(RetroGamesResponseApiModel.Erro(ResponseCodes.CREDENCIAIS_INVALIDAS));
        }

        // Cria a sessão: a resposta leva o cookie retrogames.sessao.
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme, usuario.ParaClaimsPrincipal());

        return Ok(RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>.Sucesso(usuario.ParaResponse()));
    }

    // C01: cadastro de cliente. É a única rota nova do Módulo de Compras aberta ao público.
    [HttpPost("cadastrar")]
    [AllowAnonymous]
    public async Task<IActionResult> Cadastrar([FromBody] CadastrarClienteRequestApiModel request)
    {
        var cliente = await _autenticacaoService.CadastrarClienteAsync(request.Nome, request.Email, request.Senha);

        // Após o cadastro, a sessão já começa: o cliente não precisa fazer login em seguida.
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme, cliente.ParaClaimsPrincipal());

        return StatusCode(StatusCodes.Status201Created,
            RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>.Sucesso(cliente.ParaResponse()));
    }

    // Sem atributo: vale a política padrão (usuário logado).
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(RetroGamesResponseApiModel<object>.Sucesso(null));
    }

    [HttpGet("eu")]
    public IActionResult Eu()
    {
        var dados = new UsuarioLogadoResponseApiModel
        {
            Id = User.ObterIdUsuario() ?? 0,
            Nome = User.FindFirstValue(ClaimTypes.Name) ?? string.Empty,
            Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            Perfil = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty,
        };

        return Ok(RetroGamesResponseApiModel<UsuarioLogadoResponseApiModel>.Sucesso(dados));
    }
}
