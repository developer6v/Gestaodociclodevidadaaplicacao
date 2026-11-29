using System.Transactions;
using RetroGames.Model.Filtros;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services.ServiceModels;

namespace RetroGames.Services;

public interface IJogoService
{
    Task<(List<JogoDetalheServiceModel> Itens, int Total)> ListarAsync(FiltroJogo filtro);
    Task<JogoDetalheServiceModel> BuscarPorIdAsync(int id);
    Task<JogoDetalheServiceModel> InserirAsync(Jogo jogo, List<int> idsGeneros);
    Task<JogoDetalheServiceModel> AlterarAsync(Jogo jogo, List<int> idsGeneros);
    Task DesativarAsync(int id);
}

// Monta o catálogo e aplica as regras de jogos (RN03 a RN05). Não conhece SQL nem HTTP.
public class JogoService : IJogoService
{
    private readonly IRepositorySet _repositorio;
    private readonly IUsuarioAtualService _usuarioAtual;

    public JogoService(IRepositorySet repositorio, IUsuarioAtualService usuarioAtual)
    {
        _repositorio = repositorio;
        _usuarioAtual = usuarioAtual;
    }

    public async Task<(List<JogoDetalheServiceModel> Itens, int Total)> ListarAsync(FiltroJogo filtro)
    {
        // RN04: jogos inativos só aparecem para o administrador.
        if (!_usuarioAtual.EhAdministrador)
        {
            filtro.IncluirInativos = false;
        }

        // Filtro por gênero: resolvido aqui, com LINQ. O resultado segue para o SQL como lista
        // de ids, o que mantém a contagem e a paginação no banco.
        if (filtro.IdGenero.HasValue)
        {
            var vinculos = await _repositorio.JogoGenero.ListarAsync();
            filtro.Ids = vinculos
                .Where(vinculo => vinculo.IdGenero == filtro.IdGenero.Value)
                .Select(vinculo => vinculo.IdJogo)
                .Distinct()
                .ToList();
        }

        var (jogos, total) = await _repositorio.Jogo.ListarAsync(filtro);
        var detalhes = await MontarDetalhesAsync(jogos);

        return (detalhes, total);
    }

    public async Task<JogoDetalheServiceModel> BuscarPorIdAsync(int id)
    {
        var jogo = await _repositorio.Jogo.BuscarPorIdAsync(id);

        // RN04: para quem não é administrador, jogo inativo é como se não existisse.
        if (jogo is null || (!jogo.Ativo && !_usuarioAtual.EhAdministrador))
        {
            throw new BusinessRuleException(BusinessErrors.JOGO_NAO_ENCONTRADO);
        }

        return (await MontarDetalhesAsync(new List<Jogo> { jogo })).Single();
    }

    public async Task<JogoDetalheServiceModel> InserirAsync(Jogo jogo, List<int> idsGeneros)
    {
        jogo.Nome = jogo.Nome.Trim();
        jogo.Ativo = true;
        jogo.DataCadastro = DateTime.UtcNow;
        idsGeneros = idsGeneros.Distinct().ToList();

        await ConferirReferenciasAsync(jogo, idsGeneros);

        // Jogo e vínculos são gravados juntos: ou tudo é gravado, ou nada.
        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout,
        };
        using (var transactionScope = new TransactionScope(TransactionScopeOption.Required,
                   transactionOptions, TransactionScopeAsyncFlowOption.Enabled))
        {
            jogo.Id = await _repositorio.Jogo.InserirAsync(jogo);
            await _repositorio.JogoGenero.InserirAsync(jogo.Id, idsGeneros);
            transactionScope.Complete();
        }

        return (await MontarDetalhesAsync(new List<Jogo> { jogo })).Single();
    }

    public async Task<JogoDetalheServiceModel> AlterarAsync(Jogo jogo, List<int> idsGeneros)
    {
        var atual = await _repositorio.Jogo.BuscarPorIdAsync(jogo.Id);
        if (atual is null)
        {
            throw new BusinessRuleException(BusinessErrors.JOGO_NAO_ENCONTRADO);
        }

        jogo.Nome = jogo.Nome.Trim();
        jogo.DataCadastro = atual.DataCadastro;
        idsGeneros = idsGeneros.Distinct().ToList();

        await ConferirReferenciasAsync(jogo, idsGeneros);

        var transactionOptions = new TransactionOptions
        {
            IsolationLevel = IsolationLevel.ReadCommitted,
            Timeout = TransactionManager.DefaultTimeout,
        };
        using (var transactionScope = new TransactionScope(TransactionScopeOption.Required,
                   transactionOptions, TransactionScopeAsyncFlowOption.Enabled))
        {
            await _repositorio.Jogo.AlterarAsync(jogo);
            await _repositorio.JogoGenero.RemoverPorJogoAsync(jogo.Id);
            await _repositorio.JogoGenero.InserirAsync(jogo.Id, idsGeneros);
            transactionScope.Complete();
        }

        return (await MontarDetalhesAsync(new List<Jogo> { jogo })).Single();
    }

    // RN03: exclusão lógica. O jogo nunca é apagado.
    public async Task DesativarAsync(int id)
    {
        var jogo = await _repositorio.Jogo.BuscarPorIdAsync(id);
        if (jogo is null)
        {
            throw new BusinessRuleException(BusinessErrors.JOGO_NAO_ENCONTRADO);
        }

        await _repositorio.Jogo.DesativarAsync(id);
    }

    // RN05: todo jogo referencia plataforma, condição e ao menos um gênero existentes.
    private async Task ConferirReferenciasAsync(Jogo jogo, List<int> idsGeneros)
    {
        if (await _repositorio.Plataforma.BuscarPorIdAsync(jogo.IdPlataforma) is null)
        {
            throw new BusinessRuleException(BusinessErrors.PLATAFORMA_NAO_ENCONTRADA);
        }

        var condicoes = await _repositorio.CondicaoJogo.ListarAsync();
        if (condicoes.All(condicao => condicao.Id != jogo.IdCondicaoJogo))
        {
            throw new BusinessRuleException(BusinessErrors.CONDICAO_NAO_ENCONTRADA);
        }

        var idsExistentes = (await _repositorio.Genero.ListarAsync()).Select(genero => genero.Id).ToHashSet();
        if (idsGeneros.Count == 0 || idsGeneros.Any(idGenero => !idsExistentes.Contains(idGenero)))
        {
            throw new BusinessRuleException(BusinessErrors.GENERO_NAO_ENCONTRADO);
        }
    }

    // Monta o detalhe de uma lista de jogos com LINQ. Faz sempre quatro consultas
    // (plataformas, condições, gêneros e vínculos), qualquer que seja o tamanho da lista.
    private async Task<List<JogoDetalheServiceModel>> MontarDetalhesAsync(List<Jogo> jogos)
    {
        if (jogos.Count == 0)
        {
            return new List<JogoDetalheServiceModel>();
        }

        var plataformas = await _repositorio.Plataforma.ListarAsync();
        var condicoes = await _repositorio.CondicaoJogo.ListarAsync();
        var generos = await _repositorio.Genero.ListarAsync();
        var vinculos = await _repositorio.JogoGenero.ListarPorJogosAsync(jogos.Select(jogo => jogo.Id).ToList());

        return jogos
            .Select(jogo => new JogoDetalheServiceModel
            {
                Jogo = jogo,
                NomePlataforma = plataformas
                    .Where(plataforma => plataforma.Id == jogo.IdPlataforma)
                    .Select(plataforma => plataforma.Nome)
                    .FirstOrDefault() ?? string.Empty,
                DescricaoCondicao = condicoes
                    .Where(condicao => condicao.Id == jogo.IdCondicaoJogo)
                    .Select(condicao => condicao.Descricao)
                    .FirstOrDefault() ?? string.Empty,
                Generos = vinculos
                    .Where(vinculo => vinculo.IdJogo == jogo.Id)
                    .Join(generos, vinculo => vinculo.IdGenero, genero => genero.Id, (_, genero) => genero)
                    .OrderBy(genero => genero.Nome)
                    .ToList(),
            })
            .ToList();
    }
}
