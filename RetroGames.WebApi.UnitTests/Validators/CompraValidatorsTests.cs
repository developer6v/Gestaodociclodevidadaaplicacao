using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Validators;

namespace RetroGames.WebApi.UnitTests.Validators;

// Regras de formato do Módulo de Compras, que respondem 400 com o código 3.
public class CriarPedidoRequestValidatorTests
{
    private readonly CriarPedidoRequestValidator _validator = new();

    private static CriarPedidoRequestApiModel Pedido(params (int IdJogo, int Quantidade)[] itens) => new()
    {
        Itens = itens
            .Select(item => new ItemCriarPedidoRequestApiModel { IdJogo = item.IdJogo, Quantidade = item.Quantidade })
            .ToList(),
    };

    [Fact]
    public void Validar_PedidoSemItens_Invalido()
    {
        var resultado = _validator.Validate(Pedido());

        Assert.False(resultado.IsValid);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    [InlineData(-1)]
    public void Validar_QuantidadeForaDeUmADez_Invalido(int quantidade)
    {
        var resultado = _validator.Validate(Pedido((2, quantidade)));

        Assert.False(resultado.IsValid);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    public void Validar_QuantidadeNosLimites_Valido(int quantidade)
    {
        var resultado = _validator.Validate(Pedido((2, quantidade)));

        Assert.True(resultado.IsValid);
    }

    [Fact]
    public void Validar_MesmoJogoDuasVezes_Invalido()
    {
        var resultado = _validator.Validate(Pedido((2, 1), (2, 3)));

        Assert.False(resultado.IsValid);
    }
}

public class CadastrarClienteRequestValidatorTests
{
    private readonly CadastrarClienteRequestValidator _validator = new();

    [Fact]
    public void Validar_DadosCorretos_Valido()
    {
        var resultado = _validator.Validate(new CadastrarClienteRequestApiModel
        {
            Nome = "Ana", Email = "ana@exemplo.com", Senha = "Senha1234",
        });

        Assert.True(resultado.IsValid);
    }

    [Theory]
    [InlineData("", "ana@exemplo.com", "Senha1234")]   // nome vazio
    [InlineData("Ana", "email-invalido", "Senha1234")]  // e-mail mal formado
    [InlineData("Ana", "ana@exemplo.com", "curta1")]    // senha com menos de 8 caracteres
    [InlineData("Ana", "ana@exemplo.com", "somenteletras")] // senha sem número
    public void Validar_DadosIncorretos_Invalido(string nome, string email, string senha)
    {
        var resultado = _validator.Validate(new CadastrarClienteRequestApiModel
        {
            Nome = nome, Email = email, Senha = senha,
        });

        Assert.False(resultado.IsValid);
    }
}
