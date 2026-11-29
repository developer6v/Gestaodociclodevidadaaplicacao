using RetroGames.Model.Model;
using RetroGames.Repository;

namespace RetroGames.Services;

public interface IGeneroService
{
    Task<List<Genero>> ListarAsync();
}

// Gêneros só são lidos nesta versão. O Service existe porque o controller nunca fala com o Repository.
public class GeneroService : IGeneroService
{
    private readonly IRepositorySet _repositorio;

    public GeneroService(IRepositorySet repositorio)
    {
        _repositorio = repositorio;
    }

    public Task<List<Genero>> ListarAsync() => _repositorio.Genero.ListarAsync();
}
