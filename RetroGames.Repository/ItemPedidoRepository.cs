using RetroGames.Model.Model;

namespace RetroGames.Repository;

public interface IItemPedidoRepository
{
    Task<int> InserirAsync(ItemPedido item);
    Task<List<ItemPedido>> ListarPorPedidosAsync(IReadOnlyList<int> idsPedidos);
}

// Todo o SQL da tabela tb_item_pedido.
public class ItemPedidoRepository : RepositoryBase, IItemPedidoRepository
{
    public ItemPedidoRepository(RepositoryConfig config) : base(config)
    {
    }

    public async Task<int> InserirAsync(ItemPedido item)
    {
        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao,
            @"INSERT INTO tb_item_pedido (qt_item, vl_unitario, co_pedido, co_jogo)
              VALUES (@quantidade, @valorUnitario, @idPedido, @idJogo)");
        AdicionarParametro(comando, "@quantidade", item.Quantidade);
        AdicionarParametro(comando, "@valorUnitario", item.ValorUnitario);
        AdicionarParametro(comando, "@idPedido", item.IdPedido);
        AdicionarParametro(comando, "@idJogo", item.IdJogo);
        await ExecutarGravacaoAsync(comando);

        return (int)comando.LastInsertedId;
    }

    // Os itens de uma lista de pedidos, numa única consulta.
    public async Task<List<ItemPedido>> ListarPorPedidosAsync(IReadOnlyList<int> idsPedidos)
    {
        var itens = new List<ItemPedido>();
        if (idsPedidos.Count == 0)
        {
            return itens;
        }

        await using var conexao = await AbrirConexaoAsync();
        await using var comando = CriarComando(conexao, string.Empty);
        var parametros = AdicionarParametrosDeLista(comando, "idPedido", idsPedidos);
        comando.CommandText =
            $@"SELECT co_seq_item_pedido, qt_item, vl_unitario, co_pedido, co_jogo
               FROM tb_item_pedido
               WHERE co_pedido IN ({parametros})
               ORDER BY co_seq_item_pedido";

        await using var leitor = await comando.ExecuteReaderAsync();
        while (await leitor.ReadAsync())
        {
            itens.Add(new ItemPedido
            {
                Id = leitor.GetInt32("co_seq_item_pedido"),
                Quantidade = leitor.GetInt32("qt_item"),
                ValorUnitario = leitor.GetDecimal("vl_unitario"),
                IdPedido = leitor.GetInt32("co_pedido"),
                IdJogo = leitor.GetInt32("co_jogo"),
            });
        }

        return itens;
    }
}
