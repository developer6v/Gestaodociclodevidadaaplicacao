using Microsoft.AspNetCore.Identity;
using RetroGames.Model.Model;
using RetroGames.Repository;
using RetroGames.Services;
using RetroGames.WebApi.Services;

namespace RetroGames.WebApi.Configuration;

// Registra, na injeção de dependência, cada Repository e cada Service com a sua interface.
public static class InjecaoDependenciaConfig
{
    public static IServiceCollection AddRepositorios(this IServiceCollection servicos, string connectionString)
    {
        // A configuração é uma só para a aplicação inteira (singleton);
        // os repositórios são criados por requisição (scoped).
        servicos.AddSingleton(new RepositoryConfig { ConnectionString = connectionString });

        servicos.AddScoped<IPlataformaRepository, PlataformaRepository>();
        servicos.AddScoped<IJogoRepository, JogoRepository>();
        servicos.AddScoped<IJogoGeneroRepository, JogoGeneroRepository>();
        servicos.AddScoped<IGeneroRepository, GeneroRepository>();
        servicos.AddScoped<ICondicaoJogoRepository, CondicaoJogoRepository>();
        servicos.AddScoped<IUsuarioRepository, UsuarioRepository>();
        servicos.AddScoped<IPedidoRepository, PedidoRepository>();
        servicos.AddScoped<IItemPedidoRepository, ItemPedidoRepository>();
        servicos.AddScoped<ISituacaoPedidoRepository, SituacaoPedidoRepository>();
        servicos.AddScoped<IRepositorySet, RepositorySet>();

        return servicos;
    }

    public static IServiceCollection AddServicosDeNegocio(this IServiceCollection servicos)
    {
        servicos.AddScoped<IPlataformaService, PlataformaService>();
        servicos.AddScoped<IGeneroService, GeneroService>();
        servicos.AddScoped<ICondicaoJogoService, CondicaoJogoService>();
        servicos.AddScoped<IJogoService, JogoService>();
        servicos.AddScoped<IAutenticacaoService, AutenticacaoService>();
        servicos.AddScoped<IPedidoService, PedidoService>();

        // Hash de senha (RS04) e o usuário da requisição atual.
        servicos.AddSingleton<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
        servicos.AddHttpContextAccessor();
        servicos.AddScoped<IUsuarioAtualService, UsuarioAtualService>();

        return servicos;
    }
}
