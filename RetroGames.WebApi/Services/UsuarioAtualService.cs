using RetroGames.Model.Constantes;
using RetroGames.Services;
using RetroGames.WebApi.Extensions;

namespace RetroGames.WebApi.Services;

// Implementa a interface do projeto Services lendo o usuário da requisição (o cookie de sessão).
// Assim o Service sabe quem chama sem conhecer HttpContext.
public class UsuarioAtualService : IUsuarioAtualService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UsuarioAtualService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool EstaAutenticado => _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    public int? Id => _httpContextAccessor.HttpContext?.User.ObterIdUsuario();

    public bool EhAdministrador => _httpContextAccessor.HttpContext?.User.IsInRole(Perfis.Administrador) ?? false;
}
