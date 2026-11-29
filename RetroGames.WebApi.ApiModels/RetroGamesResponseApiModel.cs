using System.Text.Json.Serialization;

namespace RetroGames.WebApi.ApiModels;

// O envelope de toda resposta da API: { "responseCode", "data", "errorMessage" }.
// Esta versão, sem Data, é usada nas respostas de erro (a propriedade data é omitida).
public class RetroGamesResponseApiModel
{
    [JsonPropertyOrder(0)]
    public int ResponseCode { get; set; } = ResponseCodes.SUCESSO;

    [JsonPropertyOrder(2)]
    public string? ErrorMessage { get; set; }

    public static RetroGamesResponseApiModel Erro((int Code, string DefaultMessage) codigo) =>
        new() { ResponseCode = codigo.Code, ErrorMessage = codigo.DefaultMessage };

    public static RetroGamesResponseApiModel Erro(int codigo, string mensagem) =>
        new() { ResponseCode = codigo, ErrorMessage = mensagem };
}

// O envelope com dados: sucesso, ou falha de validação com os erros por campo.
public class RetroGamesResponseApiModel<T> : RetroGamesResponseApiModel
{
    [JsonPropertyOrder(1)]
    public T? Data { get; set; }

    public static RetroGamesResponseApiModel<T> Sucesso(T? dados) =>
        new() { ResponseCode = ResponseCodes.SUCESSO, Data = dados };
}

// Uma página de resultados.
public class PaginaResponseApiModel<T>
{
    public List<T> Itens { get; set; } = new();
    public int Pagina { get; set; }
    public int TamanhoPagina { get; set; }
    public int TotalItens { get; set; }
    public int TotalPaginas { get; set; }
}
