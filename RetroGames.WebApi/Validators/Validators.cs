using FluentValidation;
using RetroGames.Model.Constantes;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators;

// Validators só conferem FORMATO (obrigatório, tamanho, faixa). Nenhum consulta o banco:
// regra que depende de dados gravados fica no Service.

public class ListarJogoRequestValidator : AbstractValidator<ListarJogoRequestApiModel>
{
    public ListarJogoRequestValidator()
    {
        RuleFor(request => request.Pagina)
            .GreaterThan(0).WithMessage("A página deve ser maior que zero.");
        RuleFor(request => request.TamanhoPagina)
            .InclusiveBetween(1, 50).WithMessage("O tamanho da página deve estar entre 1 e 50.");
    }
}

public class InserirPlataformaRequestValidator : AbstractValidator<InserirPlataformaRequestApiModel>
{
    public InserirPlataformaRequestValidator()
    {
        RuleFor(request => request.Nome)
            .NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(80).WithMessage("O nome pode ter até 80 caracteres.");
        RuleFor(request => request.Fabricante)
            .NotEmpty().WithMessage("Informe o fabricante.")
            .MaximumLength(80).WithMessage("O fabricante pode ter até 80 caracteres.");
        RuleFor(request => request.AnoLancamento)
            .InclusiveBetween(1970, 2100).WithMessage("Ano de lançamento inválido.");
    }
}

public class AlterarPlataformaRequestValidator : AbstractValidator<AlterarPlataformaRequestApiModel>
{
    public AlterarPlataformaRequestValidator()
    {
        RuleFor(request => request.Nome)
            .NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(80).WithMessage("O nome pode ter até 80 caracteres.");
        RuleFor(request => request.Fabricante)
            .NotEmpty().WithMessage("Informe o fabricante.")
            .MaximumLength(80).WithMessage("O fabricante pode ter até 80 caracteres.");
        RuleFor(request => request.AnoLancamento)
            .InclusiveBetween(1970, 2100).WithMessage("Ano de lançamento inválido.");
    }
}

// RN06: preço maior que zero, estoque não negativo e ano entre 1970 e 2100.
public class InserirJogoRequestValidator : AbstractValidator<InserirJogoRequestApiModel>
{
    public InserirJogoRequestValidator()
    {
        RuleFor(request => request.Nome)
            .NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(150).WithMessage("O nome pode ter até 150 caracteres.");
        RuleFor(request => request.Descricao)
            .MaximumLength(1000).WithMessage("A descrição pode ter até 1000 caracteres.");
        RuleFor(request => request.AnoLancamento)
            .InclusiveBetween(1970, 2100).WithMessage("Ano de lançamento inválido.");
        RuleFor(request => request.Preco)
            .GreaterThan(0).WithMessage("O preço deve ser maior que zero.")
            .PrecisionScale(10, 2, true).WithMessage("O preço pode ter até 2 casas decimais.");
        RuleFor(request => request.Estoque)
            .GreaterThanOrEqualTo(0).WithMessage("O estoque não pode ser negativo.");
        RuleFor(request => request.IdPlataforma)
            .GreaterThan(0).WithMessage("Selecione a plataforma.");
        RuleFor(request => request.IdCondicaoJogo)
            .GreaterThan(0).WithMessage("Selecione a condição.");
        RuleFor(request => request.IdsGeneros)
            .NotEmpty().WithMessage("Selecione ao menos um gênero.");
    }
}

public class AlterarJogoRequestValidator : AbstractValidator<AlterarJogoRequestApiModel>
{
    public AlterarJogoRequestValidator()
    {
        RuleFor(request => request.Nome)
            .NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(150).WithMessage("O nome pode ter até 150 caracteres.");
        RuleFor(request => request.Descricao)
            .MaximumLength(1000).WithMessage("A descrição pode ter até 1000 caracteres.");
        RuleFor(request => request.AnoLancamento)
            .InclusiveBetween(1970, 2100).WithMessage("Ano de lançamento inválido.");
        RuleFor(request => request.Preco)
            .GreaterThan(0).WithMessage("O preço deve ser maior que zero.")
            .PrecisionScale(10, 2, true).WithMessage("O preço pode ter até 2 casas decimais.");
        RuleFor(request => request.Estoque)
            .GreaterThanOrEqualTo(0).WithMessage("O estoque não pode ser negativo.");
        RuleFor(request => request.IdPlataforma)
            .GreaterThan(0).WithMessage("Selecione a plataforma.");
        RuleFor(request => request.IdCondicaoJogo)
            .GreaterThan(0).WithMessage("Selecione a condição.");
        RuleFor(request => request.IdsGeneros)
            .NotEmpty().WithMessage("Selecione ao menos um gênero.");
    }
}

public class LoginRequestValidator : AbstractValidator<LoginRequestApiModel>
{
    public LoginRequestValidator()
    {
        RuleFor(request => request.Email)
            .NotEmpty().WithMessage("Informe o e-mail.")
            .EmailAddress().WithMessage("E-mail inválido.");
        RuleFor(request => request.Senha)
            .NotEmpty().WithMessage("Informe a senha.");
    }
}

// C01: nome, e-mail válido e senha.
public class CadastrarClienteRequestValidator : AbstractValidator<CadastrarClienteRequestApiModel>
{
    public CadastrarClienteRequestValidator()
    {
        RuleFor(request => request.Nome)
            .NotEmpty().WithMessage("Informe o nome.")
            .MaximumLength(100).WithMessage("O nome pode ter até 100 caracteres.");
        RuleFor(request => request.Email)
            .NotEmpty().WithMessage("Informe o e-mail.")
            .EmailAddress().WithMessage("E-mail inválido.")
            .MaximumLength(150).WithMessage("O e-mail pode ter até 150 caracteres.");
        RuleFor(request => request.Senha)
            .NotEmpty().WithMessage("Informe a senha.")
            .MinimumLength(8).WithMessage("A senha deve ter pelo menos 8 caracteres.")
            .MaximumLength(100).WithMessage("A senha pode ter até 100 caracteres.")
            .Must(senha => senha is not null && senha.Any(char.IsLetter) && senha.Any(char.IsDigit))
            .WithMessage("A senha deve ter pelo menos uma letra e um número.");
    }
}

// C04: pedido com ao menos um item e quantidade de 1 a 10 (400, código 3).
public class CriarPedidoRequestValidator : AbstractValidator<CriarPedidoRequestApiModel>
{
    public CriarPedidoRequestValidator()
    {
        RuleFor(request => request.Itens)
            .NotEmpty().WithMessage("O pedido deve ter ao menos um item.");

        RuleFor(request => request.Itens)
            .Must(itens => itens is null || itens.Select(item => item.IdJogo).Distinct().Count() == itens.Count)
            .WithMessage("Cada jogo deve aparecer uma só vez no pedido.");

        RuleForEach(request => request.Itens).ChildRules(item =>
        {
            item.RuleFor(i => i.IdJogo)
                .GreaterThan(0).WithMessage("Jogo inválido.");
            item.RuleFor(i => i.Quantidade)
                .InclusiveBetween(LimitesPedido.QuantidadeMinima, LimitesPedido.QuantidadeMaxima)
                .WithMessage($"A quantidade deve estar entre {LimitesPedido.QuantidadeMinima} e {LimitesPedido.QuantidadeMaxima}.");
        });
    }
}
