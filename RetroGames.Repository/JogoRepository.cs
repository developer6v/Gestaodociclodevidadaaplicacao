using MySqlConnector;
using RetroGames.Model.Filtros;
using RetroGames.Model.Model;

namespace RetroGames.Repository;

public interface IJogoRepository
{
    Task<(List<Jogo> Itens, int Total)> ListarAsync(FiltroJogo filtro);
    Task<Jogo?> BuscarPorIdAsync(int id);
    Task<List<Jogo>> ListarPorIdsAsync(IReadOnlyList<int> ids);
    Task<int> InserirAsync(Jogo jogo);
    Task AlterarAsync(Jogo jogo);
    Task DesativarAsync(int id);
    Task<bool> BaixarEstoqueAsync(int id, int quantidade);
}

// Todo o SQL da tabela tb_jogo. Nenhuma consulta usa JOIN: quem combina jogo,
// plataforma, condição e gêneros é o JogoService, com LINQ.
public class JogoRepository : RepositoryBase, IJogoRepository
{
    private const string Colunas =
        @"co_seq_jogo, no_jogo, ds_jogo, nu_ano_lancamento, vl_preco, qt_estoque,
          st_ativo, dt_cadastro, co_plataforma, co_condicao_jogo";

    public JogoRepository(RepositoryConfig config) : base(config)
    {
    }

    // Filtros, contagem e paginação ficam no SQL, sempre com o mesmo WHERE.
    public async Task<(List<Jogo> Itens, int Total)> ListarAsync(FiltroJogo filtro)
    {
        // Lista de ids vazia: nenhum jogo atende ao filtro (IN () não é SQL válido).
        if (filtro.Ids is { Count: 0 })
        {
            return (new List<Jogo>(), 0);
        }

        await using var conexao = await AbrirConexaoAsync();

        await using var comandoTotal = CriarComando(conexao, string.Empty);
        var where = MontarFiltro(comandoTotal, filtro);
        comandoTotal.CommandText = $"SELECT COUNT(*) FROM tb_jogo {where}";
        var total = Convert.ToInt32(await comandoTotal.ExecuteScalarAsync());

        await using var comando = CriarComando(conexao, string.Empty);
        where = MontarFiltro(comando, filtro);
        comando.CommandText =
            $"SELECT {Colunas} FROM tb_jogo {where} ORDER BY no_jogo, co_seq_jogo LIMIT @limite OFFSET @deslocamento";
        AdicionarParametro(comando, "@limite", filtro.TamanhoPagina);
        AdicionarParametro(comando, "@deslocamento", (filtro.Pagina - 1) * filtro.TamanhoPagina);

        var jogos = new List<Jogo>();
        await using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
        {
            jogos.Add(Mapear(leitor));
        }

        return (jogos, total);
    }

    public async Task<Jogo?> BuscarPorIdAsync(int id)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao,
            $"SELECT {Colunas} FROM tb_jogo WHERE co_seq_jogo = @id");
        AdicionarParametro(comando, "@id", id);
        await using var leitor = await comando.ExecuteReaderAsync();

        return await leitor.ReadAsync() ? Mapear(leitor) : null;
    }

    // Usado pelo PedidoService: todos os jogos do pedido numa única consulta.
    public async Task<List<Jogo>> ListarPorIdsAsync(IReadOnlyList<int> ids)
    {
        var jogos = new List<Jogo>();
        if (ids.Count == 0)
        {
            return jogos;
        }

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, string.Empty);
        var parametros = AdicionarParametrosDeLista(comando, "id", ids);
        comando.CommandText = $"SELECT {Colunas} FROM tb_jogo WHERE co_seq_jogo IN ({parametros})";

        await using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
        {
            jogos.Add(Mapear(leitor));
        }

        return jogos;
    }

    public async Task<int> InserirAsync(Jogo jogo)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao,
            @"INSERT INTO tb_jogo (no_jogo, ds_jogo, nu_ano_lancamento, vl_preco, qt_estoque,
                                   st_ativo, dt_cadastro, co_plataforma, co_condicao_jogo)
              VALUES (@nome, @descricao, @anoLancamento, @preco, @estoque,
                      @ativo, @dataCadastro, @idPlataforma, @idCondicaoJogo)");
        AdicionarParametrosDeGravacao(comando, jogo);
        AdicionarParametro(comando, "@dataCadastro", jogo.DataCadastro);
        await ExecutarGravacaoAsync(comando);

        return (int)comando.LastInsertedId;
    }

    public async Task AlterarAsync(Jogo jogo)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao,
            @"UPDATE tb_jogo
              SET no_jogo = @nome, ds_jogo = @descricao, nu_ano_lancamento = @anoLancamento,
                  vl_preco = @preco, qt_estoque = @estoque, st_ativo = @ativo,
                  co_plataforma = @idPlataforma, co_condicao_jogo = @idCondicaoJogo
              WHERE co_seq_jogo = @id");
        AdicionarParametrosDeGravacao(comando, jogo);
        AdicionarParametro(comando, "@id", jogo.Id);
        await ExecutarGravacaoAsync(comando);
    }

    // Exclusão lógica (RN03): jogo nunca é apagado.
    public async Task DesativarAsync(int id)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao,
            "UPDATE tb_jogo SET st_ativo = FALSE WHERE co_seq_jogo = @id");
        AdicionarParametro(comando, "@id", id);
        await comando.ExecuteNonQueryAsync();
    }

    // Baixa o estoque num único UPDATE. Devolve falso quando nenhuma linha foi alterada,
    // isto é, quando o estoque atual já não cobre a quantidade (duas compras ao mesmo tempo).
    // Quem decide o que fazer com o "falso" é o PedidoService.
    public async Task<bool> BaixarEstoqueAsync(int id, int quantidade)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao,
            @"UPDATE tb_jogo
              SET qt_estoque = qt_estoque - @quantidade
              WHERE co_seq_jogo = @id AND qt_estoque >= @quantidade");
        AdicionarParametro(comando, "@quantidade", quantidade);
        AdicionarParametro(comando, "@id", id);

        return await ExecutarGravacaoAsync(comando) > 0;
    }

    // Cada filtro só entra no WHERE quando foi informado, sempre como parâmetro.
    private static string MontarFiltro(MySqlCommand comando, FiltroJogo filtro)
    {
        var condicoes = new List<string>();

        if (!filtro.IncluirInativos)
        {
            condicoes.Add("st_ativo = TRUE");
        }

        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            condicoes.Add("no_jogo LIKE @busca");
            AdicionarParametro(comando, "@busca", $"%{filtro.Busca.Trim()}%");
        }

        if (filtro.IdPlataforma.HasValue)
        {
            condicoes.Add("co_plataforma = @idPlataforma");
            AdicionarParametro(comando, "@idPlataforma", filtro.IdPlataforma.Value);
        }

        if (filtro.Ids is not null)
        {
            var parametros = AdicionarParametrosDeLista(comando, "id", filtro.Ids);
            condicoes.Add($"co_seq_jogo IN ({parametros})");
        }

        return condicoes.Count == 0 ? string.Empty : "WHERE " + string.Join(" AND ", condicoes);
    }

    private static void AdicionarParametrosDeGravacao(MySqlCommand comando, Jogo jogo)
    {
        AdicionarParametro(comando, "@nome", jogo.Nome);
        AdicionarParametro(comando, "@descricao", jogo.Descricao);
        AdicionarParametro(comando, "@anoLancamento", jogo.AnoLancamento);
        AdicionarParametro(comando, "@preco", jogo.Preco);
        AdicionarParametro(comando, "@estoque", jogo.Estoque);
        AdicionarParametro(comando, "@ativo", jogo.Ativo);
        AdicionarParametro(comando, "@idPlataforma", jogo.IdPlataforma);
        AdicionarParametro(comando, "@idCondicaoJogo", jogo.IdCondicaoJogo);
    }

    private static Jogo Mapear(MySqlDataReader leitor) => new()
    {
        Id = leitor.GetInt32("co_seq_jogo"),
        Nome = leitor.GetString("no_jogo"),
        Descricao = leitor.IsDBNull(leitor.GetOrdinal("ds_jogo")) ? null : leitor.GetString("ds_jogo"),
        AnoLancamento = leitor.GetInt32("nu_ano_lancamento"),
        Preco = leitor.GetDecimal("vl_preco"),
        Estoque = leitor.GetInt32("qt_estoque"),
        Ativo = leitor.GetBoolean("st_ativo"),
        DataCadastro = leitor.GetDateTime("dt_cadastro"),
        IdPlataforma = leitor.GetInt32("co_plataforma"),
        IdCondicaoJogo = leitor.GetInt32("co_condicao_jogo"),
    };
}
