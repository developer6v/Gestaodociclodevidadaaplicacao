using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Extensions;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

// Módulo de Compras. As duas rotas exigem usuário logado pela política padrão (RS03):
// por isso não há atributo de autorização. Sem sessão, a API responde 401 com o código 4.
[ApiController]
[Route("api/[controller]")]
public class PedidoController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidoController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    // C04: finalizar a compra.
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarPedidoRequestApiModel request)
    {
        // O dono do pedido é sempre o usuário da sessão, nunca um id enviado pelo cliente.
        var idUsuario = User.ObterIdUsuario()!.Value;

        var pedido = await _pedidoService.CriarAsync(idUsuario, request.ParaModel());

        return StatusCode(StatusCodes.Status201Created,
            RetroGamesResponseApiModel<ListarPedidoResponseApiModel>.Sucesso(pedido.ParaResponse()));
    }

    // C05: Meus pedidos. Lista só os pedidos do cliente logado.
    [HttpGet("meus")]
    public async Task<IActionResult> ListarMeus()
    {
        var idUsuario = User.ObterIdUsuario()!.Value;

        var pedidos = await _pedidoService.ListarDoUsuarioAsync(idUsuario);
        var dados = pedidos.Select(pedido => pedido.ParaResponse()).ToList();

        return Ok(RetroGamesResponseApiModel<List<ListarPedidoResponseApiModel>>.Sucesso(dados));
    }
}
