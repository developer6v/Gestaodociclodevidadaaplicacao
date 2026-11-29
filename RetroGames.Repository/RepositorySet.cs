namespace RetroGames.Repository;

// Um único objeto que dá acesso a todos os repositórios. Os Services recebem só ele.
public interface IRepositorySet
{
    IPlataformaRepository Plataforma { get; }
    IJogoRepository Jogo { get; }
    IJogoGeneroRepository JogoGenero { get; }
    IGeneroRepository Genero { get; }
    ICondicaoJogoRepository CondicaoJogo { get; }
    IUsuarioRepository Usuario { get; }
    IPedidoRepository Pedido { get; }
    IItemPedidoRepository ItemPedido { get; }
    ISituacaoPedidoRepository SituacaoPedido { get; }
}

public class RepositorySet : IRepositorySet
{
    public RepositorySet(
        IPlataformaRepository plataforma,
        IJogoRepository jogo,
        IJogoGeneroRepository jogoGenero,
        IGeneroRepository genero,
        ICondicaoJogoRepository condicaoJogo,
        IUsuarioRepository usuario,
        IPedidoRepository pedido,
        IItemPedidoRepository itemPedido,
        ISituacaoPedidoRepository situacaoPedido)
    {
        Plataforma = plataforma;
        Jogo = jogo;
        JogoGenero = jogoGenero;
        Genero = genero;
        CondicaoJogo = condicaoJogo;
        Usuario = usuario;
        Pedido = pedido;
        ItemPedido = itemPedido;
        SituacaoPedido = situacaoPedido;
    }

    public IPlataformaRepository Plataforma { get; }
    public IJogoRepository Jogo { get; }
    public IJogoGeneroRepository JogoGenero { get; }
    public IGeneroRepository Genero { get; }
    public ICondicaoJogoRepository CondicaoJogo { get; }
    public IUsuarioRepository Usuario { get; }
    public IPedidoRepository Pedido { get; }
    public IItemPedidoRepository ItemPedido { get; }
    public ISituacaoPedidoRepository SituacaoPedido { get; }
}
