using Moq;
using RetroGames.Model.Filtros;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;

namespace RetroGames.WebApi.UnitTests.Services;

// Testes unitários do JogoService: referências (RN05), filtro por gênero e montagem com LINQ.
public class JogoServiceTests
{
    private readonly Mock<IJogoRepository> _jogoRepository = new();
    private readonly Mock<IJogoGeneroRepository> _jogoGeneroRepository = new();
    private readonly Mock<IPlataformaRepository> _plataformaRepository = new();
    private readonly Mock<ICondicaoJogoRepository> _condicaoJogoRepository = new();
    private readonly Mock<IGeneroRepository> _generoRepository = new();
    private readonly Mock<IRepositorySet> _repositorio = new();
    private readonly Mock<IUsuarioAtualService> _usuarioAtual = new();

    public JogoServiceTests()
    {
        _repositorio.Setup(r => r.Jogo).Returns(_jogoRepository.Object);
        _repositorio.Setup(r => r.JogoGenero).Returns(_jogoGeneroRepository.Object);
        _repositorio.Setup(r => r.Plataforma).Returns(_plataformaRepository.Object);
        _repositorio.Setup(r => r.CondicaoJogo).Returns(_condicaoJogoRepository.Object);
        _repositorio.Setup(r => r.Genero).Returns(_generoRepository.Object);

        // Cenário padrão: plataforma 1, condição 2 e gêneros 3 e 4 existem.
        _plataformaRepository.Setup(r => r.BuscarPorIdAsync(1))
            .ReturnsAsync(new Plataforma { Id = 1, Nome = "Super Nintendo" });
        _plataformaRepository.Setup(r => r.ListarAsync())
            .ReturnsAsync(new List<Plataforma> { new() { Id = 1, Nome = "Super Nintendo" } });
        _condicaoJogoRepository.Setup(r => r.ListarAsync())
            .ReturnsAsync(new List<CondicaoJogo> { new() { Id = 2, Descricao = "Usado" } });
        _generoRepository.Setup(r => r.ListarAsync())
            .ReturnsAsync(new List<Genero> { new() { Id = 3, Nome = "Plataforma" }, new() { Id = 4, Nome = "RPG" } });
        _jogoGeneroRepository.Setup(r => r.ListarPorJogosAsync(It.IsAny<IReadOnlyList<int>>()))
            .ReturnsAsync(new List<JogoGenero>());
        _jogoRepository.Setup(r => r.ListarAsync(It.IsAny<FiltroJogo>()))
            .ReturnsAsync((new List<Jogo>(), 0));
    }

    private JogoService CriarService() => new(_repositorio.Object, _usuarioAtual.Object);

    private static Jogo NovoJogo(int idPlataforma = 1, int idCondicaoJogo = 2) => new()
    {
        Nome = "Super Mario World",
        AnoLancamento = 1990,
        Preco = 189.90m,
        Estoque = 5,
        IdPlataforma = idPlataforma,
        IdCondicaoJogo = idCondicaoJogo,
    };

    [Fact]
    public async Task Inserir_PlataformaInexistente_LancaPlataformaNaoEncontradaENaoGrava()
    {
        // Arrange
        _plataformaRepository.Setup(r => r.BuscarPorIdAsync(99)).ReturnsAsync((Plataforma?)null);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.InserirAsync(NovoJogo(idPlataforma: 99), new List<int> { 3 }));

        // Assert
        Assert.Equal(BusinessErrors.PLATAFORMA_NAO_ENCONTRADA, excecao.Erro);
        _jogoRepository.Verify(r => r.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_CondicaoInexistente_LancaCondicaoNaoEncontradaENaoGrava()
    {
        // Arrange
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.InserirAsync(NovoJogo(idCondicaoJogo: 99), new List<int> { 3 }));

        // Assert
        Assert.Equal(BusinessErrors.CONDICAO_NAO_ENCONTRADA, excecao.Erro);
        _jogoRepository.Verify(r => r.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }

    [Fact]
    public async Task Inserir_GeneroInexistente_LancaGeneroNaoEncontradoENaoGrava()
    {
        // Arrange
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.InserirAsync(NovoJogo(), new List<int> { 3, 99 }));

        // Assert
        Assert.Equal(BusinessErrors.GENERO_NAO_ENCONTRADO, excecao.Erro);
        _jogoRepository.Verify(r => r.InserirAsync(It.IsAny<Jogo>()), Times.Never);
    }

    [Fact]
    public async Task Listar_FiltrandoPorGenero_EnviaAoRepositorySoOsIdsDosJogosDoGenero()
    {
        // Arrange: os jogos 10 e 12 são do gênero 4; o jogo 11, não.
        _jogoGeneroRepository.Setup(r => r.ListarAsync()).ReturnsAsync(new List<JogoGenero>
        {
            new() { IdJogo = 10, IdGenero = 4 },
            new() { IdJogo = 11, IdGenero = 3 },
            new() { IdJogo = 12, IdGenero = 4 },
        });
        var service = CriarService();

        // Act
        await service.ListarAsync(new FiltroJogo { IdGenero = 4 });

        // Assert
        _jogoRepository.Verify(r => r.ListarAsync(It.Is<FiltroJogo>(filtro =>
            filtro.Ids != null && filtro.Ids.Count == 2 && filtro.Ids.Contains(10) && filtro.Ids.Contains(12))),
            Times.Once);
    }

    [Fact]
    public async Task Listar_SemGenero_NaoConsultaVinculosNemRestringeIds()
    {
        // Arrange
        var service = CriarService();

        // Act
        await service.ListarAsync(new FiltroJogo());

        // Assert
        _jogoGeneroRepository.Verify(r => r.ListarAsync(), Times.Never);
        _jogoRepository.Verify(r => r.ListarAsync(It.Is<FiltroJogo>(filtro => filtro.Ids == null)), Times.Once);
    }

    [Fact]
    public async Task Listar_PaginaComJogos_DevolveNomeDaPlataformaEDescricaoDaCondicao()
    {
        // Arrange
        var jogo = NovoJogo();
        jogo.Id = 10;
        _jogoRepository.Setup(r => r.ListarAsync(It.IsAny<FiltroJogo>()))
            .ReturnsAsync((new List<Jogo> { jogo }, 1));
        _jogoGeneroRepository.Setup(r => r.ListarPorJogosAsync(It.IsAny<IReadOnlyList<int>>()))
            .ReturnsAsync(new List<JogoGenero> { new() { IdJogo = 10, IdGenero = 3 } });
        var service = CriarService();

        // Act
        var (itens, total) = await service.ListarAsync(new FiltroJogo());

        // Assert: os dados das outras tabelas foram combinados com LINQ.
        var detalhe = Assert.Single(itens);
        Assert.Equal(1, total);
        Assert.Equal("Super Nintendo", detalhe.NomePlataforma);
        Assert.Equal("Usado", detalhe.DescricaoCondicao);
        Assert.Equal("Plataforma", Assert.Single(detalhe.Generos).Nome);
    }

    [Fact]
    public async Task BuscarPorId_IdInexistente_LancaJogoNaoEncontrado()
    {
        // Arrange
        _jogoRepository.Setup(r => r.BuscarPorIdAsync(9999)).ReturnsAsync((Jogo?)null);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.BuscarPorIdAsync(9999));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_NAO_ENCONTRADO, excecao.Erro);
    }

    [Fact]
    public async Task Desativar_IdInexistente_LancaJogoNaoEncontradoENaoDesativa()
    {
        // Arrange
        _jogoRepository.Setup(r => r.BuscarPorIdAsync(9999)).ReturnsAsync((Jogo?)null);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.DesativarAsync(9999));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_NAO_ENCONTRADO, excecao.Erro);
        _jogoRepository.Verify(r => r.DesativarAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task BuscarPorId_JogoInativoParaVisitante_LancaJogoNaoEncontrado()
    {
        // Arrange (RN04): quem não é administrador não vê jogo inativo.
        var jogo = NovoJogo();
        jogo.Id = 19;
        jogo.Ativo = false;
        _jogoRepository.Setup(r => r.BuscarPorIdAsync(19)).ReturnsAsync(jogo);
        _usuarioAtual.Setup(u => u.EhAdministrador).Returns(false);
        var service = CriarService();

        // Act
        var excecao = await Assert.ThrowsAsync<BusinessRuleException>(() => service.BuscarPorIdAsync(19));

        // Assert
        Assert.Equal(BusinessErrors.JOGO_NAO_ENCONTRADO, excecao.Erro);
    }

    [Fact]
    public async Task Listar_IncluirInativosPedidoPorVisitante_EnviaFiltroSemInativos()
    {
        // Arrange (RN04)
        _usuarioAtual.Setup(u => u.EhAdministrador).Returns(false);
        var service = CriarService();

        // Act
        await service.ListarAsync(new FiltroJogo { IncluirInativos = true });

        // Assert
        _jogoRepository.Verify(r => r.ListarAsync(It.Is<FiltroJogo>(filtro => !filtro.IncluirInativos)), Times.Once);
    }
}
