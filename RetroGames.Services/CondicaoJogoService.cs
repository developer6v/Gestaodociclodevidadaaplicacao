using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public interface ICondicaoJogoService
{
    Task<List<CondicaoJogo>> ListarAsync();
}

// Condições de jogo só são lidas.
public class CondicaoJogoService : ICondicaoJogoService
{
    private readonly IRepositorySet _repositorio;

    public CondicaoJogoService(IRepositorySet repositorio)
    {
        _repositorio = repositorio;
    }

    public Task<List<CondicaoJogo>> ListarAsync() => _repositorio.CondicaoJogo.ListarAsync();
}
