using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Mappers;

namespace RetroGames.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlataformaController : ControllerBase
{
    private readonly IPlataformaService _plataformaService;

    public PlataformaController(IPlataformaService plataformaService)
    {
        _plataformaService = plataformaService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Listar()
    {
        var plataformas = await _plataformaService.ListarAsync();
        var dados = plataformas.Select(plataforma => plataforma.ParaResponse()).ToList();
        return Ok(RetroGamesResponseApiModel<List<ListarPlataformaResponseApiModel>>.Sucesso(dados));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> ListarPorId(int id)
    {
        var plataforma = await _plataformaService.BuscarPorIdAsync(id);
        return Ok(RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>.Sucesso(plataforma.ParaResponse()));
    }

    [HttpPost]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<IActionResult> Inserir([FromBody] InserirPlataformaRequestApiModel request)
    {
        var criada = await _plataformaService.InserirAsync(request.ParaModel());
        var envelope = RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>.Sucesso(criada.ParaResponse());
        return CreatedAtAction(nameof(ListarPorId), new { id = criada.Id }, envelope);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<IActionResult> Alterar(int id, [FromBody] AlterarPlataformaRequestApiModel request)
    {
        var alterada = await _plataformaService.AlterarAsync(request.ParaModel(id));
        return Ok(RetroGamesResponseApiModel<ListarPlataformaResponseApiModel>.Sucesso(alterada.ParaResponse()));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Politicas.Administrador)]
    public async Task<IActionResult> Excluir(int id)
    {
        await _plataformaService.ExcluirAsync(id);
        return Ok(RetroGamesResponseApiModel<object>.Sucesso(null));
    }
}
