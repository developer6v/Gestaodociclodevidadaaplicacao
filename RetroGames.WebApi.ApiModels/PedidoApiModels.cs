namespace RetroGames.WebApi.ApiModels;

// C04: o que o carrinho envia. Só o id do jogo e a quantidade: o preço vem do banco.
public class CriarPedidoRequestApiModel
{
    public List<ItemCriarPedidoRequestApiModel> Itens { get; set; } = new();
}

public class ItemCriarPedidoRequestApiModel
{
    public int IdJogo { get; set; }
    public int Quantidade { get; set; }
}

// C05: um pedido com a situação, o total e os itens.
public class ListarPedidoResponseApiModel
{
    public int Id { get; set; }

    // Data e hora em UTC (o front-end converte para o fuso do navegador).
    public DateTime DataPedido { get; set; }

    public decimal Total { get; set; }
    public int IdSituacao { get; set; }
    public string Situacao { get; set; } = string.Empty;
    public List<ItemPedidoResponseApiModel> Itens { get; set; } = new();
}

public class ItemPedidoResponseApiModel
{
    public int IdJogo { get; set; }
    public string NomeJogo { get; set; } = string.Empty;
    public int Quantidade { get; set; }

    // Preço pago: o do momento da compra, e não o preço atual do jogo.
    public decimal PrecoUnitario { get; set; }

    public decimal Subtotal { get; set; }
}
