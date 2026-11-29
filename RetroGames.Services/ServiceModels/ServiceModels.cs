using RetroGames.Model.Model;

namespace RetroGames.Services.ServiceModels;

// Um jogo com os dados das outras tabelas, combinados com LINQ no JogoService.
public class JogoDetalheServiceModel
{
    public Jogo Jogo { get; set; } = new();
    public string NomePlataforma { get; set; } = string.Empty;
    public string DescricaoCondicao { get; set; } = string.Empty;
    public List<Genero> Generos { get; set; } = new();
}

// Um pedido com a situação e os itens, combinados com LINQ no PedidoService.
public class PedidoDetalheServiceModel
{
    public Pedido Pedido { get; set; } = new();
    public string DescricaoSituacao { get; set; } = string.Empty;
    public List<ItemPedidoDetalheServiceModel> Itens { get; set; } = new();
}

// Um item do pedido com o nome do jogo.
public class ItemPedidoDetalheServiceModel
{
    public ItemPedido Item { get; set; } = new();
    public string NomeJogo { get; set; } = string.Empty;
}
