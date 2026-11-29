using Microsoft.AspNetCore.Diagnostics;
using RetroGames.Services;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Middlewares;

// Único ponto que transforma exceções em resposta HTTP, sempre no envelope.
// Por isso nenhum controller tem try/catch.
public class GlobalExceptionHandler : IExceptionHandler
{
    private const string MensagemGenerica = "Ocorreu um erro inesperado. Tente novamente em instantes.";

    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext contexto, Exception excecao, CancellationToken cancellationToken)
    {
        RetroGamesResponseApiModel envelope;

        if (excecao is BusinessRuleException erroDeNegocio)
        {
            // Regra de negócio violada: o status e o código vêm do catálogo BusinessErrors.
            contexto.Response.StatusCode = (int)erroDeNegocio.Erro.Status;
            envelope = RetroGamesResponseApiModel.Erro(erroDeNegocio.Erro.Code, erroDeNegocio.Message);
        }
        else
        {
            // Erro inesperado: os detalhes vão só para o log; o cliente recebe uma mensagem genérica.
            _logger.LogError(excecao, "Erro não tratado em {Metodo} {Caminho}",
                contexto.Request.Method, contexto.Request.Path);
            contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
            envelope = RetroGamesResponseApiModel.Erro(ResponseCodes.ERRO, MensagemGenerica);
        }

        await contexto.Response.WriteAsJsonAsync(envelope, cancellationToken);
        return true;
    }
}
