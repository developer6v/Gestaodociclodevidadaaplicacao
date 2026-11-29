namespace RetroGames.Services;

// Diz ao Service quem está chamando, sem que ele conheça HTTP.
// A WebApi implementa esta interface lendo o cookie de sessão.
public interface IUsuarioAtualService
{
    bool EstaAutenticado { get; }
    int? Id { get; }
    bool EhAdministrador { get; }
}
