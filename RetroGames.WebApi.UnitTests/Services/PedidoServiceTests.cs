using Moq;
using RetroGames.Model.Constantes;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

// Testes unitários do PedidoService (C04 e C05). Os repositórios são mocks: nenhum teste usa o banco.
public class PedidoServiceTests
{
    private const int IdCliente = 42;

    private readonly Mock<IJogoRepository> _jogoRepository = new();
    private readonly Mock<IPedidoRepository> _pedidoRepository = new();
    private readonly Mock<IItemPedidoRepository> _itemPedidoRepository = new();
    private readonly Mock<ISituacaoPedidoRepository> _situacaoPedidoRepository = new();
    private readonly Mock<IRepositorySet> _repositorio = new();

    // Catálogo simulado: Zelda (R$ 250,00, 3 em estoque), Tetris (R$ 70,00, 9 em estoque)
    // e GoldenEye, que está inativo.
    private readonly Jogo _zelda = new() { Id = 2, Nome = "Zelda", Preco = 250.00m, Estoque = 3, Ativo = true };
    private readonly Jogo _tetris = new() { Id = 22, Nome = "Tetris", Preco = 70.00m, Estoque = 9, Ativo = true };
    private readonly Jogo _goldenEye = new() { Id = 19, Nome = "GoldenEye 007", Preco = 170.00m, Estoque = 2, Ativo = false };

    public PedidoServiceTests()
    {
        _repositorio.Setup(r => r.Jogo).Returns(_jogoRepository.Object);
        _repositorio.Setup(r => r.Pedido).Returns(_pedidoRepository.Object);
        _repositorio.Setup(r => r.ItemPedido).Returns(_itemPedidoRepository.Object);
        _repositorio.Setup(r => r.SituacaoPedido).Returns(_situacaoPedidoRepository.Object);

        // O Repository simulado devolve, do catálogo acima, só os jogos pedidos que existem.
        var catalogo = new List<Jogo> { _zelda, _tetris, _goldenEye };
        _jogoRepository.Setup(r => r.ListarPorIdsAsync(It.IsAny<IReadOnlyList<int>>()))
            .ReturnsAsync((IReadOnlyList<int> ids) => catalogo.Where(jogo => ids.Contains(jogo.Id)).ToList());
        _jogoRepository.Setup(r => r.BaixarEstoqueAsync(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(true);

        _pedidoRepository.Setup(r => r.InserirAsync(It.IsAny<Pedido>())).ReturnsAsync(100);
        _itemPedidoRepository.Setup(r => r.InserirAsync(It.IsAny<ItemPedido>())).ReturnsAsync(1);

        _situacaoPedidoRepository.Setup(r => r.ListarAsync()).ReturnsAsync(new List<SituacaoPedido>
        {
            new() { Id = SituacaoPedidoIds.Pendente, Descricao = "Pendente" },
            new() { Id = SituacaoPedidoIds.Pago, Descricao = "Pago" },
        });
    }

    private PedidoService CriarService() => new(_repositorio.Object);

    private static List<ItemPedido> Itens(params (int IdJogo, int Quantidade)[] itens) =>
        itens.Select(item => new ItemPedido { IdJogo = item.IdJogo, Quantidade = item.Quantidade }).ToList();

    private void VerificarQueNadaFoiGravado()
    {
        _pedidoRepository.Verify(r => r.InserirAsync(It.IsAny<Pedido>()), Times.Never);
        _itemPedidoRepository.Verify(r => r.InserirAsync(It.IsAny<ItemPedido>()), Times.Never);
        _jogoRepository.Verify(r => r.BaixarEstoqueAsync(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
    }

    // ---------- C04: finalizar a compra ----------

    [Fact]
    public async Task Criar_ItensValidos_DevolvePedidoPendenteComTotalCalculado()
    {
        // Arrange (caminho que dá certo): 2 Zelda (250,00) + 1 Tetris (70,00) = 570,00
        var service = CriarService();

        // Act
        var detalhe = await service.CriarAsync(IdCliente, Itens((2, 2), (22, 1)));

        // Assert
        Assert.Equal(100, detalhe.Pedido.Id);
        Assert.Equal(570.00m, detalhe.Pedido.Total);
        Assert.Equal(SituacaoPedidoIds.Pendente, detalhe.Pedido.IdSituacaoPedido);
        Assert.Equal("Pendente", detalhe.DescricaoSituacao);
        Assert.Equal(2, detalhe.Itens.Count);
    }

    [Fact]
    public async Task Criar_ItensValidos_GravaPedidoDoUsuarioLogadoComDataEmUtc()
    {
        // Arrange
        var antes = DateTime.UtcNow;
        var service = CriarService();

        // Act
        await service.CriarAsync(IdCliente, Itens((2, 1)));

        // Assert
        _pedidoRepository.Verify(r => r.InserirAsync(It.Is<Pedido>(pedido =>
            pedido.IdUsuario == IdCliente &&
            pedido.IdSituacaoPedido == SituacaoPedidoIds.Pendente &&
            pedido.Data.Kind == DateTimeKind.Utc &&
            pedido.Data >= antes && pedido.Data <= DateTime.UtcNow)), Times.Once);
    }

    [Fact]
    public async Task Criar_PrecoEnviadoPeloFront_UsaOPrecoDoBanco()
    {
        // Arrange: o cliente tenta pagar R$ 1,00 por um jogo de R$ 250,00.
        var itens = Itens((2, 1));
        itens[0].ValorUnitario = 1.00m;
        var service = CriarService();

        // Act
        var detalhe = await service.CriarAsync(IdCliente, itens);

        // Assert: o item e o total usam o preço do banco.
        Assert.Equal(250.00m, detalhe.Pedido.Total);
        _itemPedidoRepository.Verify(r => r.InserirAsync(It.Is<ItemPedido>(item =>
            item.IdJogo == 2 && item.ValorUnitario == 250.00m)), Times.Once);
    }

    [Fact]
    public async Task Criar_ItensValidos_GravaCadaItemEBaixaOEstoque()
    {
        // Arrange
        var service = CriarService();

        // Act
        await service.CriarAsync(IdCliente, Itens((2, 2), (22, 1)));

        // Assert: um item por jogo, ligado ao pedido 100, e a baixa com a quantidade comprada.
        _itemPedidoRepository.Verify(r => r.InserirAsync(It.Is<ItemPedido>(item =>
            item.IdPedido == 100 && item.IdJogo == 2 && item.Quantidade == 2)), Times.Once);
        _itemPedidoRepository.Verify(r => r.InserirAsync(It.Is<ItemPedido>(item =>
            item.IdPedido == 100 && item.IdJogo == 22 && item.Quantidade == 1)), Times.Once);
        _jogoRepository.Verify(r => r.BaixarEstoqueAsync(2, 2), Times.Once);
        _jogoRepository.Verify(r => r.BaixarEstoqueAsync(22, 1), Times.Once);
    }

    [Fact]
    public async Task Criar_JogoInexistente_LancaJogoIndisponivelENaoGravaNada()
    {
        // Arrange: o jogo 999 não existe.
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CriarAsync(IdCliente, Itens((2, 1), (999, 1))));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_INDISPONIVEL, excecao.Erro);
        VerificarQueNadaFoiGravado();
    }

    [Fact]
    public async Task Criar_JogoInativo_LancaJogoIndisponivelENaoGravaNada()
    {
        // Arrange: o jogo 19 existe, mas está inativo.
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CriarAsync(IdCliente, Itens((19, 1))));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_INDISPONIVEL, excecao.Erro);
        VerificarQueNadaFoiGravado();
    }

    [Fact]
    public async Task Criar_EstoqueInsuficiente_LancaEstoqueInsuficienteENaoGravaNada()
    {
        // Arrange: há 3 Zelda em estoque e o cliente pede 4. O Tetris, sozinho, poderia ser vendido.
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CriarAsync(IdCliente, Itens((22, 1), (2, 4))));

        // Assert: nem pedido, nem itens, nem baixa de estoque.
        Assert.Equal(BusinessErrors.ESTOQUE_INSUFICIENTE, excecao.Erro);
        VerificarQueNadaFoiGravado();
    }

    [Fact]
    public async Task Criar_EstoqueInsuficiente_MensagemDizQualJogo()
    {
        // Arrange
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CriarAsync(IdCliente, Itens((2, 4))));

        // Assert
        Assert.Equal("Estoque insuficiente para Zelda.", excecao.Message);
    }

    [Fact]
    public async Task Criar_EstoqueAcabaDuranteACompra_LancaEstoqueInsuficienteSemConcluirATransacao()
    {
        // Arrange: a conferência passou, mas outra compra levou o estoque antes da baixa.
        _jogoRepository.Setup(r => r.BaixarEstoqueAsync(2, 1)).ReturnsAsync(false);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.CriarAsync(IdCliente, Itens((2, 1))));

        // Assert: a exceção sai de dentro do TransactionScope antes do Complete(), o que desfaz
        // o pedido e os itens no banco. Depois dela, não resta transação aberta.
        Assert.Equal(BusinessErrors.ESTOQUE_INSUFICIENTE, excecao.Erro);
        Assert.Null(System.Transactions.Transaction.Current);
    }

    [Fact]
    public async Task Criar_MesmoJogoEmDuasLinhas_GravaUmSoItemComAQuantidadeSomada()
    {
        // Arrange: um jogo aparece uma só vez em cada pedido (UNIQUE em tb_item_pedido).
        var service = CriarService();

        // Act
        await service.CriarAsync(IdCliente, Itens((22, 1), (22, 2)));

        // Assert
        _itemPedidoRepository.Verify(r => r.InserirAsync(It.Is<ItemPedido>(item =>
            item.IdJogo == 22 && item.Quantidade == 3)), Times.Once);
    }

    // ---------- C05: Meus pedidos ----------

    [Fact]
    public async Task ListarDoUsuario_ComPedidos_DevolveSituacaoTotalEItensComNomeEPrecoPago()
    {
        // Arrange: o Repository já entrega os pedidos do mais recente para o mais antigo.
        _pedidoRepository.Setup(r => r.ListarPorUsuarioAsync(IdCliente)).ReturnsAsync(new List<Pedido>
        {
            new() { Id = 101, Total = 70.00m, IdUsuario = IdCliente, IdSituacaoPedido = SituacaoPedidoIds.Pendente },
            new() { Id = 100, Total = 400.00m, IdUsuario = IdCliente, IdSituacaoPedido = SituacaoPedidoIds.Pago },
        });
        // O Zelda foi comprado por R$ 200,00; hoje custa R$ 250,00.
        _itemPedidoRepository.Setup(r => r.ListarPorPedidosAsync(It.IsAny<IReadOnlyList<int>>()))
            .ReturnsAsync(new List<ItemPedido>
            {
                new() { Id = 1, IdPedido = 100, IdJogo = 2, Quantidade = 2, ValorUnitario = 200.00m },
                new() { Id = 2, IdPedido = 101, IdJogo = 22, Quantidade = 1, ValorUnitario = 70.00m },
            });
        var service = CriarService();

        // Act
        var pedidos = await service.ListarDoUsuarioAsync(IdCliente);

        // Assert: a ordem do Repository é mantida, e cada pedido vem com a situação e os seus itens.
        Assert.Equal(new[] { 101, 100 }, pedidos.Select(pedido => pedido.Pedido.Id));
        Assert.Equal("Pendente", pedidos[0].DescricaoSituacao);
        Assert.Equal("Pago", pedidos[1].DescricaoSituacao);

        var itemDoPedidoAntigo = Assert.Single(pedidos[1].Itens);
        Assert.Equal("Zelda", itemDoPedidoAntigo.NomeJogo);
        Assert.Equal(2, itemDoPedidoAntigo.Item.Quantidade);
        Assert.Equal(200.00m, itemDoPedidoAntigo.Item.ValorUnitario); // preço pago, não o atual
    }

    [Fact]
    public async Task ListarDoUsuario_QualquerUsuario_ConsultaSoOsPedidosDele()
    {
        // Arrange
        _pedidoRepository.Setup(r => r.ListarPorUsuarioAsync(It.IsAny<int>())).ReturnsAsync(new List<Pedido>());
        var service = CriarService();

        // Act
        await service.ListarDoUsuarioAsync(IdCliente);

        // Assert
        _pedidoRepository.Verify(r => r.ListarPorUsuarioAsync(IdCliente), Times.Once);
        _pedidoRepository.Verify(r => r.ListarPorUsuarioAsync(It.Is<int>(id => id != IdCliente)), Times.Never);
    }

    [Fact]
    public async Task ListarDoUsuario_SemPedidos_DevolveListaVazia()
    {
        // Arrange
        _pedidoRepository.Setup(r => r.ListarPorUsuarioAsync(IdCliente)).ReturnsAsync(new List<Pedido>());
        var service = CriarService();

        // Act
        var pedidos = await service.ListarDoUsuarioAsync(IdCliente);

        // Assert
        Assert.Empty(pedidos);
        _itemPedidoRepository.Verify(r => r.ListarPorPedidosAsync(It.IsAny<IReadOnlyList<int>>()), Times.Never);
    }
}
