using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using RetroGames.Model.Constantes;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Configuration;

public static class Politicas
{
    public const string Administrador = "SomenteAdministrador";
}

public static class AutenticacaoConfig
{
    public const string NomeDoCookie = "retrogames.sessao";

    // RS01: sessão em cookie HttpOnly e SameSite=Strict, com expiração deslizante de 2 horas.
    // O SameSite=Strict também é a defesa contra CSRF deste projeto (RS02).
    public static IServiceCollection AddAutenticacaoPorCookie(this IServiceCollection servicos)
    {
        servicos
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(opcoes =>
            {
                opcoes.Cookie.Name = NomeDoCookie;
                opcoes.Cookie.HttpOnly = true;
                opcoes.Cookie.SameSite = SameSiteMode.Strict;
                opcoes.ExpireTimeSpan = TimeSpan.FromHours(2);
                opcoes.SlidingExpiration = true;

                // A API não redireciona para uma página de login: responde 401 e 403 no envelope.
                opcoes.Events.OnRedirectToLogin = contexto =>
                    ResponderAsync(contexto.Response, StatusCodes.Status401Unauthorized, ResponseCodes.NAO_AUTENTICADO);
                opcoes.Events.OnRedirectToAccessDenied = contexto =>
                    ResponderAsync(contexto.Response, StatusCodes.Status403Forbidden, ResponseCodes.ACESSO_NEGADO);
            });

        return servicos;
    }

    private static Task ResponderAsync(HttpResponse resposta, int status, (int Code, string DefaultMessage) codigo)
    {
        resposta.StatusCode = status;
        return resposta.WriteAsJsonAsync(RetroGamesResponseApiModel.Erro(codigo));
    }
}

public static class AutorizacaoConfig
{
    // RS03: a API é segura por padrão. A FallbackPolicy exige usuário autenticado em toda rota;
    // rota pública recebe [AllowAnonymous] de forma explícita.
    public static IServiceCollection AddAutorizacao(this IServiceCollection servicos)
    {
        servicos.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(Politicas.Administrador, politica => politica.RequireRole(Perfis.Administrador));

        return servicos;
    }
}
