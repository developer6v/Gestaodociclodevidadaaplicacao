using RetroGames.Model.Constantes;
using RetroGames.Model.Filtros;
using RetroGames.Model.Model;
using RetroGames.Services.ServiceModels;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Mappers;

// Conversões entre o modelo e os ApiModels (o formato que entra e sai no JSON).

public static class PlataformaMapper
{
    public static ListarPlataformaResponseApiModel ParaResponse(this Plataforma plataforma) => new()
    {
        Id = plataforma.Id,
        Nome = plataforma.Nome,
        Fabricante = plataforma.Fabricante,
        AnoLancamento = plataforma.AnoLancamento,
    };

    public static Plataforma ParaModel(this InserirPlataformaRequestApiModel request) => new()
    {
        Nome = request.Nome,
        Fabricante = request.Fabricante.Trim(),
        AnoLancamento = request.AnoLancamento,
    };

    public static Plataforma ParaModel(this AlterarPlataformaRequestApiModel request, int id) => new()
    {
        Id = id,
        Nome = request.Nome,
        Fabricante = request.Fabricante.Trim(),
        AnoLancamento = request.AnoLancamento,
    };
}

public static class GeneroMapper
{
    public static ListarGeneroResponseApiModel ParaResponse(this Genero genero) => new()
    {
        Id = genero.Id,
        Nome = genero.Nome,
    };
}

public static class CondicaoJogoMapper
{
    public static ListarCondicaoJogoResponseApiModel ParaResponse(this CondicaoJogo condicao) => new()
    {
        Id = condicao.Id,
        Descricao = condicao.Descricao,
    };
}

public static class JogoMapper
{
    public static FiltroJogo ParaFiltro(this ListarJogoRequestApiModel request) => new()
    {
        Busca = request.Busca,
        IdPlataforma = request.IdPlataforma,
        IdGenero = request.IdGenero,
        Pagina = request.Pagina,
        TamanhoPagina = request.TamanhoPagina,
        IncluirInativos = request.IncluirInativos,
    };

    public static ListarJogoResponseApiModel ParaResponse(this JogoDetalheServiceModel detalhe) => new()
    {
        Id = detalhe.Jogo.Id,
        Nome = detalhe.Jogo.Nome,
        AnoLancamento = detalhe.Jogo.AnoLancamento,
        Preco = detalhe.Jogo.Preco,
        Estoque = detalhe.Jogo.Estoque,
        Ativo = detalhe.Jogo.Ativo,
        NomePlataforma = detalhe.NomePlataforma,
        DescricaoCondicao = detalhe.DescricaoCondicao,
        Generos = detalhe.Generos.Select(genero => genero.Nome).ToList(),
    };

    public static ListarPorIdJogoResponseApiModel ParaDetalheResponse(this JogoDetalheServiceModel detalhe) => new()
    {
        Id = detalhe.Jogo.Id,
        Nome = detalhe.Jogo.Nome,
        Descricao = detalhe.Jogo.Descricao,
        AnoLancamento = detalhe.Jogo.AnoLancamento,
        Preco = detalhe.Jogo.Preco,
        Estoque = detalhe.Jogo.Estoque,
        Ativo = detalhe.Jogo.Ativo,
        IdPlataforma = detalhe.Jogo.IdPlataforma,
        NomePlataforma = detalhe.NomePlataforma,
        IdCondicaoJogo = detalhe.Jogo.IdCondicaoJogo,
        DescricaoCondicao = detalhe.DescricaoCondicao,
        Generos = detalhe.Generos.Select(genero => genero.ParaResponse()).ToList(),
    };

    public static PaginaResponseApiModel<ListarJogoResponseApiModel> ParaPaginaResponse(
        this (List<JogoDetalheServiceModel> Itens, int Total) resultado, ListarJogoRequestApiModel request) => new()
    {
        Itens = resultado.Itens.Select(detalhe => detalhe.ParaResponse()).ToList(),
        Pagina = request.Pagina,
        TamanhoPagina = request.TamanhoPagina,
        TotalItens = resultado.Total,
        TotalPaginas = (int)Math.Ceiling(resultado.Total / (double)request.TamanhoPagina),
    };

    public static Jogo ParaModel(this InserirJogoRequestApiModel request) => new()
    {
        Nome = request.Nome,
        Descricao = DescricaoOuNulo(request.Descricao),
        AnoLancamento = request.AnoLancamento,
        Preco = request.Preco,
        Estoque = request.Estoque,
        IdPlataforma = request.IdPlataforma,
        IdCondicaoJogo = request.IdCondicaoJogo,
    };

    public static Jogo ParaModel(this AlterarJogoRequestApiModel request, int id) => new()
    {
        Id = id,
        Nome = request.Nome,
        Descricao = DescricaoOuNulo(request.Descricao),
        AnoLancamento = request.AnoLancamento,
        Preco = request.Preco,
        Estoque = request.Estoque,
        Ativo = request.Ativo,
        IdPlataforma = request.IdPlataforma,
        IdCondicaoJogo = request.IdCondicaoJogo,
    };

    // Descrição vazia vira null: a coluna ds_jogo é opcional.
    private static string? DescricaoOuNulo(string? descricao) =>
        string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
}

public static class UsuarioMapper
{
    public static UsuarioLogadoResponseApiModel ParaResponse(this Usuario usuario) => new()
    {
        Id = usuario.Id,
        Nome = usuario.Nome,
        Email = usuario.Email,
        Perfil = Perfis.ObterNome(usuario.IdPerfil),
    };
}

public static class PedidoMapper
{
    // Do request só saem o id do jogo e a quantidade: o preço é definido pelo PedidoService.
    public static List<ItemPedido> ParaModel(this CriarPedidoRequestApiModel request) =>
        request.Itens
            .Select(item => new ItemPedido { IdJogo = item.IdJogo, Quantidade = item.Quantidade })
            .ToList();

    public static ListarPedidoResponseApiModel ParaResponse(this PedidoDetalheServiceModel detalhe) => new()
    {
        Id = detalhe.Pedido.Id,
        // O banco guarda a data em UTC sem fuso; marcar como UTC faz o JSON sair com "Z".
        DataPedido = DateTime.SpecifyKind(detalhe.Pedido.Data, DateTimeKind.Utc),
        Total = detalhe.Pedido.Total,
        IdSituacao = detalhe.Pedido.IdSituacaoPedido,
        Situacao = detalhe.DescricaoSituacao,
        Itens = detalhe.Itens
            .Select(item => new ItemPedidoResponseApiModel
            {
                IdJogo = item.Item.IdJogo,
                NomeJogo = item.NomeJogo,
                Quantidade = item.Item.Quantidade,
                PrecoUnitario = item.Item.ValorUnitario,
                Subtotal = item.Item.ValorUnitario * item.Item.Quantidade,
            })
            .ToList(),
    };
}
