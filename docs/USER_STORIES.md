# Sprint do Módulo de Compras

Este arquivo é o espelho do quadro da sprint. O quadro compartilhado com o professor tem um cartão por história e um item por tarefa.

| Item | Valor |
| --- | --- |
| **Objetivo da sprint** | O cliente se cadastra, monta o carrinho, compra e acompanha os seus pedidos. |
| **Fim** | 29/11/2026 (entrega) |
| **Apresentação** | 01/12/2026 |
| **Versão** | Básica (grupo de 1 ou 2 estudantes): C01 a C05 |
| **Situações do quadro** | A fazer, Em andamento, Concluído |
| **Ligação com o código** | A mensagem de cada commit cita a história. Ex.: `C04: finaliza a compra com pedido, itens e baixa de estoque em uma só transação` |

Responsável por todas as tarefas: Otávio de Oliveira.

---

## C01 — Cadastro de cliente

**Como** visitante, **quero** criar a minha conta com nome, e-mail e senha, **para** poder comprar na loja.

**Critérios de aceite**

- [x] `POST /api/Autenticacao/cadastrar` é público (`[AllowAnonymous]`) e responde **201** com `id`, `nome`, `email` e `perfil`.
- [x] Cria um usuário **ativo**, com perfil **Cliente** (`co_perfil = 2`) e a senha guardada só como **hash** (RS04).
- [x] Depois do cadastro, a **sessão já começa**: a resposta traz o cookie `retrogames.sessao`.
- [x] Nome vazio, e-mail mal formado ou senha fraca: **400**, código **3**, com os erros por campo em `data`.
- [x] E-mail já cadastrado: **409**, código **106**, "Já existe uma conta com este e-mail.".
- [x] A tela `/cadastro` tem link na tela de Login, mostra as regras da senha e os erros embaixo de cada campo.

**Tarefas**

| Tarefa | Camada |
| --- | --- |
| Erro `EMAIL_JA_CADASTRADO` (106) no `BusinessErrors` | Service |
| `CadastrarClienteAsync` no `AutenticacaoService`, com hash e tratamento de `RegistroDuplicadoException` | Service |
| `CadastrarClienteRequestApiModel` e `CadastrarClienteRequestValidator` | API |
| Action `Cadastrar` no `AutenticacaoController`, com `SignInAsync` | Endpoint |
| `AutenticacaoServiceTests` e `CadastrarClienteRequestValidatorTests` | Testes |
| `autenticacaoApi.cadastrar` e tela `Cadastro` | Tela |

---

## C02 — Cliente logado

**Como** cliente logado, **quero** ver no menu o Carrinho e os Meus pedidos, **para** chegar rápido às minhas compras.

**Critérios de aceite**

- [x] Logado como Cliente, o menu mostra **Carrinho** e **Meus pedidos**.
- [x] O cliente **não vê** o menu Administração, e `/admin/...` o leva de volta ao catálogo.
- [x] Mesmo burlando a tela, a API recusa: rota de administração responde **403**, código **5**.
- [x] O F5 mantém o login (`GET /api/Autenticacao/eu`), sem nada de sessão no `localStorage`.

**Tarefas**

| Tarefa | Camada |
| --- | --- |
| Menu do `Layout` conforme o perfil (`ehAdministrador`) | Tela |
| `RotaProtegida` sem `somenteAdministrador` para as rotas do cliente | Tela |
| Rotas `/carrinho` e `/meus-pedidos` no `App.jsx` | Tela |

---

## C03 — Carrinho

**Como** cliente, **quero** juntar jogos num carrinho e ajustar as quantidades, **para** comprar tudo de uma vez.

**Critérios de aceite**

- [x] O botão de adicionar fica no **detalhe do jogo** e não funciona para jogo **esgotado**.
- [x] A quantidade vai de **1 a 10**, e dá para **remover** itens e ver o **total**.
- [x] O carrinho fica no navegador (`localStorage`) e sobrevive ao F5.
- [x] O carrinho **não é token de sessão**: a RS01 continua valendo.
- [x] O menu mostra o **contador** de itens.
- [x] `/carrinho` exige login: sem sessão, vai para o Login e volta depois.

**Tarefas**

| Tarefa | Camada |
| --- | --- |
| `carrinhoContext`, `CarrinhoProvider` e `useCarrinho`, com leitura e gravação no `localStorage` | Tela |
| Botão "Adicionar ao carrinho" no `DetalheJogo`, bloqueado sem estoque | Tela |
| Tela `Carrinho`: itens, quantidade, remover, esvaziar e total | Tela |
| Contador do carrinho no `Layout` | Tela |

---

## C04 — Finalizar compra

**Como** cliente logado, **quero** finalizar a compra do carrinho, **para** que os jogos sejam reservados para mim.

**Critérios de aceite**

- [x] `POST /api/Pedido` só com sessão: sem login, **401**, código **4**.
- [x] Pedido com ao menos um item e quantidade de 1 a 10; senão, **400**, código **3**.
- [x] Jogo inexistente ou inativo: **400**, código **110**.
- [x] Estoque insuficiente: **409**, código **111**, com o nome do jogo na mensagem.
- [x] O **preço vem do banco**, nunca do front: o corpo leva só `idJogo` e `quantidade`.
- [x] O pedido nasce **Pendente**, com a data em **UTC** e o **total calculado no Service**.
- [x] Pedido, itens e baixa de estoque ficam em **uma só transação**: se falhar, nada é gravado.
- [x] Sucesso responde **201** com o pedido; a tela esvazia o carrinho e leva a Meus pedidos.

**Tarefas**

| Tarefa | Camada |
| --- | --- |
| Tabelas `tb_situacao_pedido`, `tb_pedido` e `tb_item_pedido` (`database/04_modulo_compras.sql`) | Tabela |
| Modelos `SituacaoPedido`, `Pedido`, `ItemPedido` e constantes `SituacaoPedidoIds` | Modelo |
| `PedidoRepository`, `ItemPedidoRepository` e `SituacaoPedidoRepository`; `ListarPorIdsAsync` e `BaixarEstoqueAsync` no `JogoRepository` | Repository |
| Erros 110 e 111 no `BusinessErrors`; `PedidoService.CriarAsync` com `TransactionScope` | Service |
| `PedidoServiceTests`: caminho que dá certo, 110, 111, preço do banco, Pendente, UTC e "não grava nada" | Testes |
| `CriarPedidoRequestApiModel`, `CriarPedidoRequestValidator` e `PedidoController.Criar` | Endpoint |
| Resumo, botão "Finalizando..." e mensagens de erro na tela `Carrinho` | Tela |

---

## C05 — Meus pedidos

**Como** cliente logado, **quero** ver os pedidos que já fiz, **para** acompanhar a situação de cada um.

**Critérios de aceite**

- [x] `GET /api/Pedido/meus` só com sessão: sem login, **401**, código **4**.
- [x] Lista **só os pedidos do cliente logado**: o id do usuário vem da sessão.
- [x] Ordem: do **mais recente** para o mais antigo.
- [x] Cada pedido mostra **situação**, **total** e **itens** (jogo, quantidade e **preço pago**).
- [x] Sem pedidos, a tela mostra o estado vazio com o próximo passo (ir ao catálogo).
- [x] `/meus-pedidos` exige login: sem sessão, vai para o Login e volta depois.

**Tarefas**

| Tarefa | Camada |
| --- | --- |
| `PedidoRepository.ListarPorUsuarioAsync`, com a ordenação no SQL, e `ItemPedidoRepository.ListarPorPedidosAsync` | Repository |
| `PedidoService.ListarDoUsuarioAsync`, combinando pedido, situação, itens e jogos com LINQ | Service |
| Testes de Meus pedidos no `PedidoServiceTests` | Testes |
| `ListarPedidoResponseApiModel`, `PedidoMapper` e `PedidoController.ListarMeus` | Endpoint |
| `pedidoApi.listarMeus` e tela `MeusPedidos` | Tela |

---

## Itens de qualidade (valem para todas as histórias)

- [x] Camadas Controller → Service → Repository, um Repository por tabela, composição com LINQ e transação só no Service.
- [x] Todas as respostas no envelope; RS01 a RS06 valendo; só o `/cadastrar` com `[AllowAnonymous]`.
- [x] Interface responsiva (360 px e 1366 px), com identidade visual própria e as heurísticas de Nielsen.
- [x] `dotnet test` passa e `npm run build` termina sem erros.
- [x] Especificação atualizada em `docs/ESPECIFICACAO.md`.

## Revisão da sprint

**Planejado × entregue**

| História | Planejado | Entregue | Como foi conferido |
| --- | --- | --- | --- |
| C01 Cadastro de cliente | Sim | Sim | Testes unitários; cadastro pela tela, com erro de senha fraca e e-mail repetido (409, código 106) |
| C02 Cliente logado | Sim | Sim | Menu do cliente na tela; `/admin/jogos` volta ao catálogo; `POST /api/Plataforma` como cliente responde 403, código 5 |
| C03 Carrinho | Sim | Sim | Adicionar, alterar, remover e total na tela, em 1366 px e 360 px; o carrinho continua depois de recarregar a página |
| C04 Finalizar compra | Sim | Sim | Testes unitários; compra real no MySQL com o estoque baixado; estoque insuficiente (409, código 111) sem gravar pedido, item nem baixa |
| C05 Meus pedidos | Sim | Sim | Testes unitários; lista do cliente, do mais recente para o mais antigo; outro cliente vê a lista vazia |

**O que ficou pronto**

- As cinco histórias da versão básica, com API, telas, testes e especificação atualizada.
- 51 testes unitários passando (`dotnet test`) e `npm run build` sem erros.
- Uma compra completa pela interface: cadastro, carrinho, finalização e o pedido em Meus pedidos.

**O que não ficou e por quê**

- A queda de estoque por duas compras simultâneas (o `UPDATE` que não altera nenhuma linha) está coberta só por teste unitário: não foi reproduzida com duas requisições ao mesmo tempo no banco.
- C06 a C08 não fazem parte da versão básica. Os códigos de erro 107 a 109, 112 e 113 já estão no catálogo, sem uso.

**O que melhorar na próxima sprint**

- Começar o quadro no primeiro dia e mover os cartões a cada avanço, em vez de concentrar o trabalho perto da entrega.
