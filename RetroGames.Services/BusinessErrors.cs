using System.Net;

namespace RetroGames.Services;

// Catálogo dos erros de negócio: código (a partir de 100), mensagem padrão e o status HTTP
// com que a API responde. Cada erro é definido uma única vez, aqui.
public static class BusinessErrors
{
    // Catálogo e Administração (Espec. 5.3)
    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PLATAFORMA_NAO_ENCONTRADA =
        (100, "Plataforma não encontrada.", HttpStatusCode.NotFound);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PLATAFORMA_NOME_DUPLICADO =
        (101, "Já existe uma plataforma com este nome.", HttpStatusCode.Conflict);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PLATAFORMA_POSSUI_JOGOS =
        (102, "Não é possível excluir: existem jogos desta plataforma.", HttpStatusCode.Conflict);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) JOGO_NAO_ENCONTRADO =
        (103, "Jogo não encontrado.", HttpStatusCode.NotFound);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) CONDICAO_NAO_ENCONTRADA =
        (104, "Condição de jogo não encontrada.", HttpStatusCode.NotFound);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) GENERO_NAO_ENCONTRADO =
        (105, "Gênero não encontrado.", HttpStatusCode.NotFound);

    // Módulo de Compras (documento do desafio). A versão básica usa 106, 110 e 111;
    // os demais já ficam no catálogo, com os códigos exatos, para a versão completa.
    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) EMAIL_JA_CADASTRADO =
        (106, "Já existe uma conta com este e-mail.", HttpStatusCode.Conflict);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) GENERO_NOME_DUPLICADO =
        (107, "Já existe um gênero com este nome.", HttpStatusCode.Conflict);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) GENERO_POSSUI_JOGOS =
        (108, "Não é possível excluir: existem jogos com este gênero.", HttpStatusCode.Conflict);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PEDIDO_NAO_ENCONTRADO =
        (109, "Pedido não encontrado.", HttpStatusCode.NotFound);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) JOGO_INDISPONIVEL =
        (110, "Um ou mais jogos não estão disponíveis para venda.", HttpStatusCode.BadRequest);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) ESTOQUE_INSUFICIENTE =
        (111, "Estoque insuficiente.", HttpStatusCode.Conflict);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) SITUACAO_NAO_ENCONTRADA =
        (112, "Situação de pedido não encontrada.", HttpStatusCode.NotFound);

    public static readonly (int Code, string DefaultMessage, HttpStatusCode Status) PEDIDO_DE_OUTRO_USUARIO =
        (113, "Você não tem acesso a este pedido.", HttpStatusCode.Forbidden);
}

// Lançada pelo Service quando uma regra de negócio é violada. Guarda o erro do catálogo;
// a API responde com o status dele. A mensagem pode detalhar o erro (por exemplo, o nome do jogo),
// mas o código e o status são sempre os do catálogo.
public class BusinessRuleException : Exception
{
    public BusinessRuleException((int Code, string DefaultMessage, HttpStatusCode Status) erro, string? mensagem = null)
        : base(mensagem ?? erro.DefaultMessage)
    {
        Erro = erro;
    }

    public (int Code, string DefaultMessage, HttpStatusCode Status) Erro { get; }
}
