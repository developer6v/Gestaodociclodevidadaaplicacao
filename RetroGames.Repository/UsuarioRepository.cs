using MySqlConnector;
using RetroGames.Model.Model;

namespace RetroGames.Repository;

public interface IUsuarioRepository
{
    Task<Usuario?> BuscarPorEmailAsync(string email);
    Task<Usuario?> BuscarPorIdAsync(int id);
    Task<bool> ExisteComPerfilAsync(int idPerfil);
    Task<int> InserirAsync(Usuario usuario);
}

// Todo o SQL da tabela tb_usuario.
public class UsuarioRepository : RepositoryBase, IUsuarioRepository
{
    private const string Colunas =
        "co_seq_usuario, no_usuario, ds_email, ds_senha_hash, st_ativo, dt_cadastro, co_perfil";

    public UsuarioRepository(RepositoryConfig config) : base(config)
    {
    }

    public async Task<Usuario?> BuscarPorEmailAsync(string email)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao,
            $"SELECT {Colunas} FROM tb_usuario WHERE ds_email = @email");
        AdicionarParametro(comando, "@email", email);
        await using var leitor = await comando.ExecuteReaderAsync();

        return await leitor.ReadAsync() ? Mapear(leitor) : null;
    }

    public async Task<Usuario?> BuscarPorIdAsync(int id)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao,
            $"SELECT {Colunas} FROM tb_usuario WHERE co_seq_usuario = @id");
        AdicionarParametro(comando, "@id", id);
        await using var leitor = await comando.ExecuteReaderAsync();

        return await leitor.ReadAsync() ? Mapear(leitor) : null;
    }

    // "Existe administrador": usado para criar o administrador inicial uma única vez.
    public async Task<bool> ExisteComPerfilAsync(int idPerfil)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao,
            "SELECT COUNT(*) FROM tb_usuario WHERE co_perfil = @idPerfil");
        AdicionarParametro(comando, "@idPerfil", idPerfil);

        return Convert.ToInt32(await comando.ExecuteScalarAsync()) > 0;
    }

    public async Task<int> InserirAsync(Usuario usuario)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao,
            @"INSERT INTO tb_usuario (no_usuario, ds_email, ds_senha_hash, st_ativo, dt_cadastro, co_perfil)
              VALUES (@nome, @email, @senhaHash, @ativo, @dataCadastro, @idPerfil)");
        AdicionarParametro(comando, "@nome", usuario.Nome);
        AdicionarParametro(comando, "@email", usuario.Email);
        AdicionarParametro(comando, "@senhaHash", usuario.SenhaHash);
        AdicionarParametro(comando, "@ativo", usuario.Ativo);
        AdicionarParametro(comando, "@dataCadastro", usuario.DataCadastro);
        AdicionarParametro(comando, "@idPerfil", usuario.IdPerfil);
        await ExecutarGravacaoAsync(comando);

        return (int)comando.LastInsertedId;
    }

    private static Usuario Mapear(MySqlDataReader leitor) => new()
    {
        Id = leitor.GetInt32("co_seq_usuario"),
        Nome = leitor.GetString("no_usuario"),
        Email = leitor.GetString("ds_email"),
        SenhaHash = leitor.GetString("ds_senha_hash"),
        Ativo = leitor.GetBoolean("st_ativo"),
        DataCadastro = leitor.GetDateTime("dt_cadastro"),
        IdPerfil = leitor.GetInt32("co_perfil"),
    };
}
