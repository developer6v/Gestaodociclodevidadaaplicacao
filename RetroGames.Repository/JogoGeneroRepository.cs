using RetroGames.Model.Model;

namespace RetroGames.Repository;

public interface IJogoGeneroRepository
{
    Task<List<JogoGenero>> ListarAsync();
    Task<List<JogoGenero>> ListarPorJogosAsync(IReadOnlyList<int> idsJogos);
    Task InserirAsync(int idJogo, IReadOnlyList<int> idsGeneros);
    Task RemoverPorJogoAsync(int idJogo);
}

// Todo o SQL da tabela tb_jogo_genero (vínculos N:N entre jogos e gêneros).
public class JogoGeneroRepository : RepositoryBase, IJogoGeneroRepository
{
    public JogoGeneroRepository(RepositoryConfig config) : base(config)
    {
    }

    public async Task<List<JogoGenero>> ListarAsync()
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, "SELECT co_jogo, co_genero FROM tb_jogo_genero");
        return await LerAsync(comando);
    }

    // Os vínculos de uma lista de jogos, numa única consulta.
    public async Task<List<JogoGenero>> ListarPorJogosAsync(IReadOnlyList<int> idsJogos)
    {
        if (idsJogos.Count == 0)
        {
            return new List<JogoGenero>();
        }

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, string.Empty);
        var parametros = AdicionarParametrosDeLista(comando, "idJogo", idsJogos);
        comando.CommandText = $"SELECT co_jogo, co_genero FROM tb_jogo_genero WHERE co_jogo IN ({parametros})";
        return await LerAsync(comando);
    }

    public async Task InserirAsync(int idJogo, IReadOnlyList<int> idsGeneros)
    {
        await using var conexao = await AbrirConexaoAsync();
        foreach (var idGenero in idsGeneros)
        {
            await using var comando = CriarComando(conexao,
                "INSERT INTO tb_jogo_genero (co_jogo, co_genero) VALUES (@idJogo, @idGenero)");
            AdicionarParametro(comando, "@idJogo", idJogo);
            AdicionarParametro(comando, "@idGenero", idGenero);
            await ExecutarGravacaoAsync(comando);
        }
    }

    public async Task RemoverPorJogoAsync(int idJogo)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, "DELETE FROM tb_jogo_genero WHERE co_jogo = @idJogo");
        AdicionarParametro(comando, "@idJogo", idJogo);
        await comando.ExecuteNonQueryAsync();
    }

    private static async Task<List<JogoGenero>> LerAsync(MySqlConnector.MySqlCommand comando)
    {
        var vinculos = new List<JogoGenero>();
        await using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
        {
            vinculos.Add(new JogoGenero
            {
                IdJogo = leitor.GetInt32("co_jogo"),
                IdGenero = leitor.GetInt32("co_genero"),
            });
        }

        return vinculos;
    }
}
