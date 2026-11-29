using MySqlConnector;

namespace RetroGames.Repository;

// Guarda a connection string. O valor chega pelo Program.cs, lido do .env.
public class RepositoryConfig
{
    public string ConnectionString { get; set; } = string.Empty;
}

// Lançada quando o MySQL recusa um valor repetido numa coluna UNIQUE (erro 1062).
public class RegistroDuplicadoException : Exception
{
    public RegistroDuplicadoException(Exception? causa = null)
        : base("Registro duplicado em coluna UNIQUE.", causa)
    {
    }
}

// Tudo o que os repositórios reaproveitam: conexão, comando, parâmetros e gravação.
// Não tem SQL de nenhuma tabela.
public abstract class RepositoryBase
{
    private const int ErroRegistroDuplicado = 1062;

    private readonly RepositoryConfig _config;

    protected RepositoryBase(RepositoryConfig config)
    {
        _config = config;
    }

    // Abre uma conexão. Dentro de um TransactionScope aberto pelo Service,
    // a conexão entra sozinha na transação: o Repository não controla transações.
    protected async Task<MySqlConnection> AbrirConexaoAsync()
    {
        var conexao = new MySqlConnection(_config.ConnectionString);
        await conexao.OpenAsync();
        return conexao;
    }

    protected static MySqlCommand CriarComando(MySqlConnection conexao, string sql)
    {
        var comando = conexao.CreateCommand();
        comando.CommandText = sql;
        return comando;
    }

    // Todo valor entra como parâmetro (RS06): nunca é concatenado no SQL.
    protected static void AdicionarParametro(MySqlCommand comando, string nome, object? valor)
    {
        comando.Parameters.AddWithValue(nome, valor ?? DBNull.Value);
    }

    // Monta "@p0, @p1, ..." para um IN (...). Só os NOMES dos parâmetros vão para o SQL;
    // os valores continuam entrando como parâmetros.
    protected static string AdicionarParametrosDeLista(MySqlCommand comando, string prefixo, IReadOnlyList<int> valores)
    {
        var nomes = new List<string>();
        for (var i = 0; i < valores.Count; i++)
        {
            var nome = $"@{prefixo}{i}";
            AdicionarParametro(comando, nome, valores[i]);
            nomes.Add(nome);
        }

        return string.Join(", ", nomes);
    }

    // INSERT e UPDATE passam por aqui: é o único lugar que converte o erro 1062.
    protected static async Task<int> ExecutarGravacaoAsync(MySqlCommand comando)
    {
        try
        {
            return await comando.ExecuteNonQueryAsync();
        }
        catch (MySqlException erro) when (erro.Number == ErroRegistroDuplicado)
        {
            throw new RegistroDuplicadoException(erro);
        }
    }
}
