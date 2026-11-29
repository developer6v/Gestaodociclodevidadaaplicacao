using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JogoController : ControllerBase
{
    private readonly IJogoService _jogoService;

    public JogoController(IJogoService jogoService)
    {
        _jogoService = jogoService;
    }

    // Catálogo paginado, com filtros na query string: ?busca=zelda&idPlataforma=2&pagina=1
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Listar([FromQuery] ListarJogoRequestApiModel request)
    {
        var resultado = await _jogoService.ListarAsync(request.ParaFiltro());
        var pagina = resultado.ParaPaginaResponse(request);
        return Ok(RetroGamesResponseApiModel<PaginaResponseApiModel<ListarJogoResponseApiModel>>.Sucesso(pagina));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> ListarPorId(int id)
    {
        var detalhe = await _jogoService.BuscarPorIdAsync(id);
        return Ok(RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>.Sucesso(detalhe.ParaDetalheResponse()));
    }

    [HttpPost]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<IActionResult> Inserir([FromBody] InserirJogoRequestApiModel request)
    {
        // Os gêneros vão ao Service separados do jogo: são gravados em tb_jogo_genero.
        var criado = await _jogoService.InserirAsync(request.ParaModel(), request.IdsGeneros);
        var envelope = RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>.Sucesso(criado.ParaDetalheResponse());
        return CreatedAtAction(nameof(ListarPorId), new { id = criado.Jogo.Id }, envelope);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<IActionResult> Alterar(int id, [FromBody] AlterarJogoRequestApiModel request)
    {
        var alterado = await _jogoService.AlterarAsync(request.ParaModel(id), request.IdsGeneros);
        return Ok(RetroGamesResponseApiModel<ListarPorIdJogoResponseApiModel>.Sucesso(alterado.ParaDetalheResponse()));
    }

    // O DELETE não apaga o jogo: só o desativa (RN03).
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<IActionResult> Excluir(int id)
    {
        await _jogoService.DesativarAsync(id);
        return Ok(RetroGamesResponseApiModel<object>.Sucesso(null));
    }
}
