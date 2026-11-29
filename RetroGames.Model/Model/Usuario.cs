namespace RetroGames.Model.Model;

// Tabela tb_usuario
public class Usuario
{
    // co_seq_usuario
    public int Id { get; set; }

    // no_usuario
    public string Nome { get; set; } = string.Empty;

    // ds_email
    public string Email { get; set; } = string.Empty;

    // ds_senha_hash (nunca a senha: só o hash do PasswordHasher)
    public string SenhaHash { get; set; } = string.Empty;

    // st_ativo
    public bool Ativo { get; set; }

    // dt_cadastro (UTC)
    public DateTime DataCadastro { get; set; }

    // co_perfil
    public int IdPerfil { get; set; }
}
