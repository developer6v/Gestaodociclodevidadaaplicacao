using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.ActionFilters;

// Roda antes de toda action. Se o argumento tem um validator e ele acusa erro,
// a action nem é chamada: a API responde 400 com o código 3 e os erros por campo em data.
public class FluentValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext contexto, ActionExecutionDelegate proximo)
    {
        foreach (var parametro in contexto.ActionDescriptor.Parameters)
        {
            contexto.ActionArguments.TryGetValue(parametro.Name, out var argumento);

            if (argumento is null)
            {
                // Corpo ausente: 400 com o código 2 (proteção extra).
                if (parametro.BindingInfo?.BindingSource == BindingSource.Body)
                {
                    contexto.Result = new BadRequestObjectResult(
                        RetroGamesResponseApiModel.Erro(ResponseCodes.MODEL_NULL));
                    return;
                }

                continue;
            }

            var tipoDoValidator = typeof(IValidator<>).MakeGenericType(argumento.GetType());
            if (contexto.HttpContext.RequestServices.GetService(tipoDoValidator) is not IValidator validator)
            {
                continue;
            }

            var resultado = await validator.ValidateAsync(
                new ValidationContext<object>(argumento), contexto.HttpContext.RequestAborted);
            if (resultado.IsValid)
            {
                continue;
            }

            // { "campo": ["mensagem", ...] }, com o nome do campo em camelCase, como no JSON.
            var errosPorCampo = resultado.Errors
                .GroupBy(erro => ParaCamelCase(erro.PropertyName))
                .ToDictionary(grupo => grupo.Key, grupo => grupo.Select(erro => erro.ErrorMessage).ToArray());

            contexto.Result = new BadRequestObjectResult(new RetroGamesResponseApiModel<Dictionary<string, string[]>>
            {
                ResponseCode = ResponseCodes.MODEL_STATE_INVALIDO.Code,
                ErrorMessage = ResponseCodes.MODEL_STATE_INVALIDO.DefaultMessage,
                Data = errosPorCampo,
            });
            return;
        }

        await proximo();
    }

    // "Itens[0].Quantidade" → "itens[0].quantidade"
    private static string ParaCamelCase(string nomeDoCampo)
    {
        var partes = nomeDoCampo
            .Split('.')
            .Select(parte => parte.Length == 0 ? parte : char.ToLowerInvariant(parte[0]) + parte[1..]);
        return string.Join('.', partes);
    }
}
