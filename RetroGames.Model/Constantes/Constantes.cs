namespace RetroGames.Model.Constantes;

// Chaves fixas de tb_condicao_jogo (mesmos valores do script 02_dados_exemplo.sql)
public static class CondicaoJogoIds
{
    public const int Novo = 1;
    public const int Usado = 2;
    public const int Recondicionado = 3;
}

// Chaves fixas de tb_perfil
public static class PerfilIds
{
    public const int Administrador = 1;
    public const int Cliente = 2;
}

// Nomes dos perfis, usados nas claims do login e nas políticas de autorização
public static class Perfis
{
    public const string Administrador = "Administrador";
    public const string Cliente = "Cliente";

    public static string ObterNome(int idPerfil) =>
        idPerfil == PerfilIds.Administrador ? Administrador : Cliente;
}

// Chaves fixas de tb_situacao_pedido (mesmos valores do script 04_modulo_compras.sql)
public static class SituacaoPedidoIds
{
    public const int Pendente = 1;
    public const int Pago = 2;
    public const int Enviado = 3;
    public const int Cancelado = 4;
}

// Limites de quantidade de um item do pedido (C03 e C04)
public static class LimitesPedido
{
    public const int QuantidadeMinima = 1;
    public const int QuantidadeMaxima = 10;
}
