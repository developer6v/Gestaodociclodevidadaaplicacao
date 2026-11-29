using System.Transactions;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services.ServiceModels;

namespace RetroGames.Services;

public interface IPedidoService
{
    Task<PedidoDetalheServiceModel> CriarAsync(int idUsuario, List<ItemPedido> itensSolicitados);
    Task<List<PedidoDetalheServiceModel>> ListarDoUsuarioAsync(int idUsuario);
}

// Regras do Módulo de Compras: finalizar a compra (C04) e Meus pedidos (C05).
// Não conhece SQL nem HTTP.
public class PedidoService : IPedidoService
{
    private readonly IRepositorySet _repositorio;

    public PedidoService(IRepositorySet repositorio)
    {
        _repositorio = repositorio;
    }

    // C04. Do que o cliente envia, o Service só aproveita o id do jogo e a quantidade:
    // o preço vem sempre do banco, nunca do front.
    public async Task<PedidoDetalheServiceModel> CriarAsync(int idUsuario, List<ItemPedido> itensSolicitados)
    {
        // Um jogo aparece uma só vez em cada pedido: linhas repetidas do mesmo jogo são somadas.
        var itens = itensSolicitados
            .GroupBy(item => item.IdJogo)
            .Select(grupo => new ItemPedido { IdJogo = grupo.Key, Quantidade = grupo.Sum(item => item.Quantidade) })
            .ToList();

        var jogos = await _repositorio.Jogo.ListarPorIdsAsync(itens.Select(item => item.IdJogo).ToList());

        // Jogo inexistente ou inativo: 400, código 110.
        var algumIndisponivel = itens.Any(item => !jogos.Any(jogo => jogo.Id == item.IdJogo && jogo.Ativo));
        if (algumIndisponivel)
        {
            throw new BusinessRuleException(BusinessErrors.JOGO_INDISPONIVEL);
        }

        // Estoque insuficiente: 409, código 111. A mensagem diz qual jogo (heurística 9 de Nielsen).
        foreach (var item in itens)
        {
            var jogo = jogos.Single(candidato => candidato.Id == item.IdJogo);
            if (item.Quantidade > jogo.Estoque)
            {
                throw new BusinessRuleException(BusinessErrors.ESTOQUE_INSUFICIENTE,
                    $"Estoque insuficiente para {jogo.Nome}.");
            }

            item.ValorUnitario = jogo.Preco; // preço do banco, no momento da compra
        }

        var pedido = new Pedido
        {
            Data = DateTime.UtcNow,
            Total = itens.Sum(item => item.ValorUnitario * item.Quantidade),
            IdUsuario = idUsuario,
            IdSituacaoPedido = SituacaoPedidoIds.Pendente,
        };

        // Pedido, itens e baixa de estoque numa só transação: ou tudo é gravado, ou nada.
        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout,
        };
        using (var transactionScope = new TransactionScope(TransactionScopeOption.Required,
                   transactionOptions, TransactionScopeAsyncFlowOption.Enabled))
        {
            pedido.Id = await _repositorio.Pedido.InserirAsync(pedido);

            foreach (var item in itens)
            {
                item.IdPedido = pedido.Id;
                item.Id = await _repositorio.ItemPedido.InserirAsync(item);

                // Se outra compra levou o estoque entre a conferência e a baixa, o UPDATE não altera
                // nenhuma linha. Sair daqui sem o Complete() desfaz o pedido e os itens já gravados.
                var baixou = await _repositorio.Jogo.BaixarEstoqueAsync(item.IdJogo, item.Quantidade);
                if (!baixou)
                {
                    var nomeJogo = jogos.Single(jogo => jogo.Id == item.IdJogo).Nome;
                    throw new BusinessRuleException(BusinessErrors.ESTOQUE_INSUFICIENTE,
                        $"Estoque insuficiente para {nomeJogo}.");
                }
            }

            transactionScope.Complete();
        }

        var situacoes = await _repositorio.SituacaoPedido.ListarAsync();
        return MontarDetalhes(new List<Pedido> { pedido }, itens, jogos, situacoes).Single();
    }

    // C05. Só os pedidos do usuário informado, do mais recente para o mais antigo.
    public async Task<List<PedidoDetalheServiceModel>> ListarDoUsuarioAsync(int idUsuario)
    {
        var pedidos = await _repositorio.Pedido.ListarPorUsuarioAsync(idUsuario);
        if (pedidos.Count == 0)
        {
            return new List<PedidoDetalheServiceModel>();
        }

        var itens = await _repositorio.ItemPedido.ListarPorPedidosAsync(pedidos.Select(pedido => pedido.Id).ToList());
        var jogos = await _repositorio.Jogo.ListarPorIdsAsync(itens.Select(item => item.IdJogo).Distinct().ToList());
        var situacoes = await _repositorio.SituacaoPedido.ListarAsync();

        return MontarDetalhes(pedidos, itens, jogos, situacoes);
    }

    // Combina pedido, situação, itens e nome do jogo com LINQ, mantendo a ordem dos pedidos.
    private static List<PedidoDetalheServiceModel> MontarDetalhes(
        List<Pedido> pedidos, List<ItemPedido> itens, List<Jogo> jogos, List<SituacaoPedido> situacoes)
    {
        return pedidos
            .Select(pedido => new PedidoDetalheServiceModel
            {
                Pedido = pedido,
                DescricaoSituacao = situacoes
                    .Where(situacao => situacao.Id == pedido.IdSituacaoPedido)
                    .Select(situacao => situacao.Descricao)
                    .FirstOrDefault() ?? string.Empty,
                Itens = itens
                    .Where(item => item.IdPedido == pedido.Id)
                    .Select(item => new ItemPedidoDetalheServiceModel
                    {
                        Item = item,
                        NomeJogo = jogos
                            .Where(jogo => jogo.Id == item.IdJogo)
                            .Select(jogo => jogo.Nome)
                            .FirstOrDefault() ?? string.Empty,
                    })
                    .ToList(),
            })
            .ToList();
    }
}
