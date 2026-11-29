using DotNetEnv;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RetroGames.Services;
using RetroGames.WebApi.ActionFilters;
using RetroGames.WebApi.ApiModels;
using RetroGames.WebApi.Configuration;
using RetroGames.WebApi.Middlewares;

// Carrega o .env da raiz do repositório (RS05). Precisa vir antes do CreateBuilder,
// porque é ele que lê as variáveis de ambiente para a configuração.
Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string não encontrada. Crie o arquivo .env na raiz do repositório, " +
        "a partir do .env.example, com a linha ConnectionStrings__Default.");
}

// ---- Serviços (injeção de dependência) ----
builder.Services.AddRepositorios(connectionString);
builder.Services.AddServicosDeNegocio();

builder.Services.AddAutenticacaoPorCookie();
builder.Services.AddAutorizacao();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services
    .AddControllers(opcoes => opcoes.Filters.Add<FluentValidationFilter>())
    .ConfigureApiBehaviorOptions(opcoes =>
    {
        // JSON malformado ou parâmetro de tipo errado (?pagina=abc): 400 com o código 3, no envelope.
        opcoes.InvalidModelStateResponseFactory = _ =>
            new BadRequestObjectResult(RetroGamesResponseApiModel.Erro(ResponseCodes.MODEL_STATE_INVALIDO));
    });

builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

// ---- Pipeline: a sequência de etapas por onde toda requisição passa ----
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    // O Swagger é público só em desenvolvimento; sem o AllowAnonymous, a política padrão o bloquearia.
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(opcoes => opcoes.SwaggerEndpoint("/openapi/v1.json", "RetroGames v1"));
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Administrador inicial: criado na primeira subida, com e-mail e senha lidos do .env.
var emailAdmin = app.Configuration["AdminInicial:Email"];
var senhaAdmin = app.Configuration["AdminInicial:Senha"];
if (string.IsNullOrWhiteSpace(emailAdmin) || string.IsNullOrWhiteSpace(senhaAdmin))
{
    app.Logger.LogWarning(
        "AdminInicial__Email e AdminInicial__Senha não estão no .env: o administrador inicial não foi criado.");
}
else
{
    using var escopo = app.Services.CreateScope();
    var autenticacaoService = escopo.ServiceProvider.GetRequiredService<IAutenticacaoService>();
    await autenticacaoService.GarantirAdministradorInicialAsync(emailAdmin, senhaAdmin);
}

app.Run();

public partial class Program;
