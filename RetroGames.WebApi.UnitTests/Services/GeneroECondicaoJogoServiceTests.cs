using Moq;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

// Gêneros e condições só leem dados, mas também ganham um teste: assim todo Service tem testes.
public class GeneroServiceTests
{
    [Fact]
    public async Task Listar_ComGenerosNoRepository_DevolveOsMesmosGeneros()
    {
        // Arrange
        var generos = new List<Genero> { new() { Id = 1, Nome = "Ação" }, new() { Id = 2, Nome = "Aventura" } };
        var generoRepository = new Mock<IGeneroRepository>();
        generoRepository.Setup(r => r.ListarAsync()).ReturnsAsync(generos);
        var repositorio = new Mock<IRepositorySet>();
        repositorio.Setup(r => r.Genero).Returns(generoRepository.Object);
        var service = new GeneroService(repositorio.Object);

        // Act
        var resultado = await service.ListarAsync();

        // Assert
        Assert.Equal(generos, resultado);
    }
}

public class CondicaoJogoServiceTests
{
    [Fact]
    public async Task Listar_ComCondicoesNoRepository_DevolveAsMesmasCondicoes()
    {
        // Arrange
        var condicoes = new List<CondicaoJogo> { new() { Id = 1, Descricao = "Novo" }, new() { Id = 2, Descricao = "Usado" } };
        var condicaoJogoRepository = new Mock<ICondicaoJogoRepository>();
        condicaoJogoRepository.Setup(r => r.ListarAsync()).ReturnsAsync(condicoes);
        var repositorio = new Mock<IRepositorySet>();
        repositorio.Setup(r => r.CondicaoJogo).Returns(condicaoJogoRepository.Object);
        var service = new CondicaoJogoService(repositorio.Object);

        // Act
        var resultado = await service.ListarAsync();

        // Assert
        Assert.Equal(condicoes, resultado);
    }
}
