# Sprint 8 - Prática guiada RetroGames MVC - Respostas

> Observação: o roteiro cita .NET 8, mas `RetroGamesMVC.csproj` usa `net10.0`.
> Se a IDE só tiver o SDK 8, troque `<TargetFramework>net10.0</TargetFramework>` por `net8.0`.
> Executar: `dotnet run --launch-profile http` e abrir http://localhost:5193/.

## Exercício 1 - Reconhecer os arquivos

Fluxo de `POST /Home/Criar`:

1. Navegador envia o formulário (cliente, jogoId, quantidade + token antiforgery).
2. `Program.cs` - rota convencional `{controller=Home}/{action=Index}/{id?}` resolve `HomeController.Criar`.
3. `HomeController.Criar` (Controller) - `[HttpPost]` + `[ValidateAntiForgeryToken]`; recebe os campos por model binding.
4. `PedidoService.Criar` (Service) - valida cliente e quantidade.
5. `JogoRepository.Buscar` (Repository) - localiza o jogo na lista em memória.
6. `PedidoRepository.Salvar` (Repository) - cria o `Pedido` e adiciona na lista.
7. Controller monta `PaginaModel`, define `Mensagem` e retorna `View("Index", pagina)`.
8. `Views/Home/Index.cshtml` (View) gera o HTML dentro de `_Layout.cshtml`.

Porta x rota: a porta 5193 pertence ao servidor (Kestrel) e está em `Properties/launchSettings.json`.
A rota `/Home/Criar` é resolvida pelo MVC em `Program.cs` e identifica Controller + ação.

AddSingleton: cria uma única instância de `JogoRepository` e `PedidoRepository` para todo o processo.
Por isso a lista de pedidos é a mesma em todas as requisições; se fosse `AddScoped` ou `AddTransient`,
cada requisição teria uma lista nova e os pedidos "sumiriam". Ao encerrar o processo a memória é liberada.

## Exercício 2 - Modificar um jogo

Alteração em `Repositories/JogoRepository.cs`:
`new Jogo(2, "Super Metroid", 299.90m)` -> `new Jogo(2, "The Legend of Zelda: A Link to the Past", 399.90m)`.

Por que o título aparece no pedido e o preço não: `PedidoRepository.Salvar` copia apenas `jogo.Titulo`
para o `Pedido` (Model `Pedido` não tem preço), e `Index.cshtml` originalmente só mostrava `@jogo.Id - @jogo.Titulo`.
A View `Views/Home/Index.cshtml` pode exibir o preço na lista do catálogo (feito no Exercício 3).

## Exercício 3 - Alterar a apresentação

- `Views/Home/Index.cshtml`: `<h1>Catálogo RetroGames</h1>` e `@jogo.Titulo - R$ @jogo.Preco.ToString("F2")`.
- `Views/Shared/_Layout.cshtml`: marca do menu alterada para "RetroGames Store" e link "Sobre" adicionado ao menu.

View x Layout: título, catálogo, formulário e tabela vêm da View (entram em `@RenderBody()`);
navbar, marca, rodapé e scripts vêm do layout e aparecem em todas as páginas.

- `@model PaginaModel`: declara o tipo que a View recebe (diretiva, uma vez por arquivo).
- `@Model`: a instância passada pelo Controller em `View(pagina)`.
- `@jogo`: variável local do `foreach` sobre `Model.Jogos`.

## Exercício 4 - Investigar a validação

Previsão: `quantidade < 1` dispara `ArgumentException("Informe o cliente e uma quantidade maior que zero.")`.
Teste: removendo `min="1"` e enviando 0, o Controller captura a exceção e a mensagem aparece no alerta azul;
nenhum pedido é criado. (`min="1"` foi recolocado após o teste.)

Por que a regra fica no Service: o atributo HTML é apenas conveniência do navegador e pode ser contornado
(DevTools, curl, Postman). O Service é a única camada por onde todo pedido passa, então é onde a regra é garantida.

## Exercício 5 - Nova página MVC

- Etapa A: action `Sobre()` com `[HttpGet]` retornando `View()` em `HomeController.cs`.
- Etapa B: acessar `/Home/Sobre` sem a View gera `InvalidOperationException: The view 'Sobre' was not found`,
  listando os caminhos pesquisados (`/Views/Home/Sobre.cshtml`, `/Views/Shared/Sobre.cshtml`).
- Etapa C: criado `Views/Home/Sobre.cshtml` apenas com o conteúdo de `@RenderBody()`.
- Etapa D: a página aparece com menu e rodapé do layout; o link "Voltar ao catálogo" leva a `/`.

`View()` sem argumento usa o nome da ação como nome da View e procura em `Views/{Controller}/{Action}.cshtml`.
O Tag Helper `asp-controller`/`asp-action` gera `href="/"` a partir da rota convencional.

## Exercício 6 - Redirecionar para a nova página

- Action `Informacoes()` retorna `RedirectToAction(nameof(Sobre))`.
- Acessando `/Home/Informacoes`, a aba Rede mostra: `GET /Home/Informacoes` -> `302 Found` com `Location: /Home/Sobre`,
  seguido de `GET /Home/Sobre` -> `200 OK`. A URL na barra muda para `/Home/Sobre`.
- Acesso direto a `/Home/Sobre`: uma única requisição `200`.

Se `Informacoes` retornasse `View()`: o MVC procuraria `Views/Home/Informacoes.cshtml`, que não existe,
e daria o mesmo erro de View não encontrada do Exercício 5, etapa B.

## Checagem de compreensão

1. Porta 5193: `Properties/launchSettings.json`. Rota convencional: `Program.cs` (`MapControllerRoute`).
2. `HomeController.Criar`, marcada com `[HttpPost]`.
3. `_ViewImports.cshtml`: usings e Tag Helpers para todas as Views. `_ViewStart.cshtml`: define `Layout = "_Layout"`.
   `_Layout.cshtml`: HTML compartilhado com `@RenderBody()`.
4. O Controller cria o `PaginaModel` e passa em `View(pagina)`; `@Model.Jogos` lê a lista de jogos desse objeto.
5. Os pedidos ficam em uma `List<Pedido>` dentro de um Singleton em memória; encerrar o processo apaga a lista.
6. `View()` renderiza HTML na mesma requisição (1 resposta 200). `RedirectToAction` responde 302 e o navegador
   faz uma segunda requisição para a nova URL.

## Resultados observados nos testes (03/11/2026, SDK .NET 10.0.403)

```
GET /                      -> 200
  <a class="navbar-brand" href="/">RetroGames Store</a>
  <h1>Catálogo RetroGames</h1>
  <li>1 - Super Mario World - R$ 249,90</li>
  <li>2 - The Legend of Zelda: A Link to the Past - R$ 399,90</li>
  <li>3 - Chrono Trigger - R$ 549,90</li>

POST /Home/Criar (Ana, jogoId=2, quantidade=1) -> 200
  <p class="alert alert-info">Pedido #1 criado.</p>
  <tr><td>1</td><td>Ana</td><td>The Legend of Zelda: A Link to the Past</td><td>1</td></tr>

POST /Home/Criar (Ana, jogoId=2, quantidade=0) -> 200
  <p class="alert alert-info">Informe o cliente e uma quantidade maior que zero.</p>
  (nenhum pedido novo na tabela)

GET /Home/Sobre (com a View)   -> 200, <title>Sobre - RetroGamesMVC</title>, menu e rodapé do layout
GET /Home/Sobre (sem a View)   -> 500
  InvalidOperationException: The view 'Sobre' was not found.
  searched: /Views/Home/Sobre.cshtml  /Views/Shared/Sobre.cshtml

GET /Home/Informacoes          -> 302 Found, Location: /Home/Sobre
  seguido de GET /Home/Sobre   -> 200 (URL final: http://localhost:5193/Home/Sobre)

Reinício do aplicativo         -> GET / mostra 0 pedidos (lista em memória foi descartada)
```
