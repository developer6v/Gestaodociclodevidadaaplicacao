# RetroGames — Especificação técnica, versão 1.1

**Escopo desta versão:** Módulo de Catálogo e Administração (versão 1.0, documento *RetroGames — Arquitetura e Stack*, do professor) mais o **Módulo de Compras, versão básica (C01 a C05)**.

Este arquivo registra **só o que mudou** em relação à versão 1.0. A numeração das seções é a mesma do documento original; seção que não aparece aqui continua valendo como está lá.

## 1.2 Funcionalidades (acréscimos)

| Código | Funcionalidade |
| --- | --- |
| C01 | Cadastro de cliente, com a sessão iniciada após o cadastro |
| C02 | Menu do cliente logado: Carrinho e Meus pedidos, sem a Administração |
| C03 | Carrinho no navegador (`localStorage`): adicionar, alterar quantidade (1 a 10), remover e total |
| C04 | Finalização da compra: pedido, itens e baixa de estoque em uma só transação |
| C05 | Meus pedidos: pedidos do cliente logado, do mais recente para o mais antigo |

Ficam fora desta versão (são da versão completa): detalhe do pedido (C06), gestão de pedidos pelo administrador (C07) e manutenção de gêneros (C08).

## 4.2 Tabelas (acréscimos)

Script: `database/04_modulo_compras.sql`. Mesma convenção de nomes (4.1) e mesmas restrições (4.3): só PK, FK com comportamento padrão, `NOT NULL` e `UNIQUE`; nenhum trigger, function, `CHECK` ou ação referencial.

| Tabela | Tipo | Descrição | Relacionamentos |
| --- | --- | --- | --- |
| `tb_situacao_pedido` | Domínio | Situação do pedido. Dados fixos: 1 Pendente, 2 Pago, 3 Enviado, 4 Cancelado | 1:N com `tb_pedido` |
| `tb_pedido` | Principal | Compra de um cliente: data (UTC), total e situação | N:1 com `tb_usuario` e `tb_situacao_pedido` |
| `tb_item_pedido` | Dependente | Jogo comprado em um pedido, com a quantidade e o preço do momento da compra | N:1 com `tb_pedido` e `tb_jogo` |

| Tabela | Colunas |
| --- | --- |
| `tb_situacao_pedido` | `co_situacao_pedido`, `ds_situacao_pedido` (UNIQUE) |
| `tb_pedido` | `co_seq_pedido`, `dt_pedido`, `vl_total`, `co_usuario`, `co_situacao_pedido` |
| `tb_item_pedido` | `co_seq_item_pedido`, `qt_item`, `vl_unitario`, `co_pedido`, `co_jogo`; UNIQUE (`co_pedido`, `co_jogo`) |

Todas as colunas são obrigatórias. Classes de modelo: `SituacaoPedido`, `Pedido` e `ItemPedido`; constantes `SituacaoPedidoIds` e `LimitesPedido`.

## 5.2 Endpoints (acréscimos)

| Método | Rota | Acesso | Descrição |
| --- | --- | --- | --- |
| POST | `/api/Autenticacao/cadastrar` | Público | Cadastra um cliente e cria a sessão (C01) |
| POST | `/api/Pedido` | Autenticado | Finaliza a compra (C04) |
| GET | `/api/Pedido/meus` | Autenticado | Lista os pedidos do usuário logado (C05) |

Só o `/cadastrar` recebe `[AllowAnonymous]`. As rotas de `/api/Pedido` não têm atributo: vale a política padrão (RS03), e sem sessão a API responde 401 com o código 4.

### Contratos

`POST /api/Autenticacao/cadastrar`

```json
{ "nome": "Ana Souza", "email": "ana@exemplo.com", "senha": "Senha1234" }
```

Resposta 201, com o cookie `retrogames.sessao`:

```json
{ "responseCode": 0, "data": { "id": 2, "nome": "Ana Souza", "email": "ana@exemplo.com", "perfil": "Cliente" }, "errorMessage": null }
```

`POST /api/Pedido` — o corpo leva só o jogo e a quantidade; o preço nunca vem do front.

```json
{ "itens": [ { "idJogo": 2, "quantidade": 1 }, { "idJogo": 22, "quantidade": 2 } ] }
```

Resposta 201 (e cada item de `GET /api/Pedido/meus`, que responde 200 com uma lista):

```json
{
  "responseCode": 0,
  "data": {
    "id": 1,
    "dataPedido": "2026-11-29T23:10:00Z",
    "total": 389.70,
    "idSituacao": 1,
    "situacao": "Pendente",
    "itens": [
      { "idJogo": 2, "nomeJogo": "The Legend of Zelda: A Link to the Past", "quantidade": 1, "precoUnitario": 249.90, "subtotal": 249.90 },
      { "idJogo": 22, "nomeJogo": "Tetris", "quantidade": 2, "precoUnitario": 69.90, "subtotal": 139.80 }
    ]
  },
  "errorMessage": null
}
```

## 5.3 Códigos (acréscimos em `BusinessErrors`)

`ResponseCodes` não mudou. Os códigos abaixo são exatamente os do documento do desafio. A versão básica **usa** 106, 110 e 111; os demais já estão no catálogo, reservados para a versão completa.

| Código · Status | Constante | Mensagem padrão | Em uso |
| --- | --- | --- | --- |
| 106 · 409 | `EMAIL_JA_CADASTRADO` | Já existe uma conta com este e-mail. | Sim (C01) |
| 107 · 409 | `GENERO_NOME_DUPLICADO` | Já existe um gênero com este nome. | Não |
| 108 · 409 | `GENERO_POSSUI_JOGOS` | Não é possível excluir: existem jogos com este gênero. | Não |
| 109 · 404 | `PEDIDO_NAO_ENCONTRADO` | Pedido não encontrado. | Não |
| 110 · 400 | `JOGO_INDISPONIVEL` | Um ou mais jogos não estão disponíveis para venda. | Sim (C04) |
| 111 · 409 | `ESTOQUE_INSUFICIENTE` | Estoque insuficiente. | Sim (C04) |
| 112 · 404 | `SITUACAO_NAO_ENCONTRADA` | Situação de pedido não encontrada. | Não |
| 113 · 403 | `PEDIDO_DE_OUTRO_USUARIO` | Você não tem acesso a este pedido. | Não |

No erro 111, a mensagem da resposta diz qual jogo ficou sem estoque (por exemplo, "Estoque insuficiente para Tetris."). O código e o status continuam os do catálogo: a `BusinessRuleException` aceita uma mensagem opcional, e sem ela usa a mensagem padrão.

## 6. Segurança (como o módulo atende)

| ID | No Módulo de Compras |
| --- | --- |
| RS01 | O carrinho fica no `localStorage` (chave `retrogames.carrinho`), mas guarda só jogos e quantidades. Nenhum token ou dado de sessão sai do cookie `HttpOnly`. |
| RS03 | Rotas de pedido exigem login pela política padrão. O dono do pedido é sempre o usuário da sessão (`User.ObterIdUsuario()`), nunca um id enviado pelo cliente. |
| RS04 | A senha do cliente é guardada só como hash (`PasswordHasher`), como a do administrador. |
| RS06 | Todo SQL novo usa parâmetros, inclusive as listas `IN (...)`: só os nomes dos parâmetros são montados em texto. |

## 7. Regras de negócio (acréscimos)

| ID | Regra | Implementação |
| --- | --- | --- |
| RN07 | **E-mail único.** Não pode haver duas contas com o mesmo e-mail. O e-mail é guardado sem espaços e em minúsculas. Violação: HTTP 409, código 106. | `AutenticacaoService`, com o UNIQUE de `ds_email` |
| RN08 | **Cliente novo.** O cadastro cria um usuário ativo, com perfil Cliente e a senha em hash. A senha tem ao menos 8 caracteres, com letra e número. | `AutenticacaoService` e `CadastrarClienteRequestValidator` |
| RN09 | **Conteúdo do pedido.** O pedido tem ao menos um item, cada jogo aparece uma vez e a quantidade vai de 1 a 10. Violação: HTTP 400, código 3. | `CriarPedidoRequestValidator` |
| RN10 | **Jogo disponível.** Todo jogo do pedido precisa existir e estar ativo. Violação: HTTP 400, código 110. | `PedidoService` |
| RN11 | **Estoque.** A quantidade pedida não pode passar do estoque. Violação: HTTP 409, código 111. | `PedidoService`, com a baixa condicionada em `JogoRepository.BaixarEstoqueAsync` |
| RN12 | **Preço e total.** O preço de cada item é o do banco no momento da compra; o total é calculado no Service. Nenhum valor vem do front. | `PedidoService` |
| RN13 | **Nascimento do pedido.** O pedido nasce Pendente, com a data em UTC. | `PedidoService` |
| RN14 | **Tudo ou nada.** Pedido, itens e baixa de estoque são gravados em uma só transação (`TransactionScope`). Se algo falha, nada fica gravado. | `PedidoService` |
| RN15 | **Meus pedidos.** O cliente vê só os próprios pedidos, do mais recente para o mais antigo, com situação, total e itens (jogo, quantidade e preço pago). | `PedidoService` e `PedidoRepository` |

**Sobre a RN11 e duas compras ao mesmo tempo.** O Service confere o estoque antes de gravar. Se outra compra levar o estoque entre a conferência e a baixa, o `UPDATE ... WHERE qt_estoque >= @quantidade` não altera nenhuma linha, o Repository devolve `false` e o Service lança o erro 111 de dentro da transação, sem chamar `Complete()`. O banco desfaz o pedido e os itens já gravados. É o mesmo desenho do `UNIQUE` com conferência no Service (seção 3.5).

## 7.1 Rastreabilidade (acréscimos)

| Funcionalidade | Endpoints | Regras | Classes principais | Testes |
| --- | --- | --- | --- | --- |
| C01 Cadastro de cliente | `POST /api/Autenticacao/cadastrar` | RN07, RN08, RS04 | `AutenticacaoController`, `AutenticacaoService`, `UsuarioRepository`, `CadastrarClienteRequestValidator`; tela `Cadastro` | `AutenticacaoServiceTests`, `CadastrarClienteRequestValidatorTests` |
| C02 Cliente logado | `GET /api/Autenticacao/eu` | RS03 | `Layout`, `AutenticacaoProvider`, `RotaProtegida` | — |
| C03 Carrinho | — (fica no navegador) | RS01 | `CarrinhoProvider`, `useCarrinho`, telas `DetalheJogo` e `Carrinho` | — |
| C04 Finalizar compra | `POST /api/Pedido` | RN09 a RN14 | `PedidoController`, `PedidoService`, `PedidoRepository`, `ItemPedidoRepository`, `JogoRepository`, `CriarPedidoRequestValidator`; tela `Carrinho` | `PedidoServiceTests`, `CriarPedidoRequestValidatorTests` |
| C05 Meus pedidos | `GET /api/Pedido/meus` | RN15 | `PedidoController`, `PedidoService`, `PedidoRepository`, `ItemPedidoRepository`, `SituacaoPedidoRepository`; tela `MeusPedidos` | `PedidoServiceTests` |

O traço indica que não há teste unitário específico: C02 e C03 são só de front-end, e o escopo de testes da seção 9 é o back-end.

Também foram escritos os testes da Aula 9 para o catálogo: `PlataformaServiceTests`, `JogoServiceTests`, `GeneroServiceTests` e `CondicaoJogoServiceTests`.

## 8. Front-end (acréscimos)

| Arquivo | Responsabilidade |
| --- | --- |
| `api/servicos.js` | Ganha `autenticacaoApi.cadastrar` e `pedidoApi` (`finalizar` e `listarMeus`) |
| `contexts/CarrinhoProvider.jsx`, `carrinhoContext.js`, `hooks/useCarrinho.js` | Estado do carrinho, guardado no `localStorage` |
| `components/Layout.jsx` | Menu do cliente: Carrinho, com contador, e Meus pedidos |
| `components/RotaProtegida.jsx` | Sem `somenteAdministrador`, exige só o login |

| Página | Rota | Acesso | Responsabilidade |
| --- | --- | --- | --- |
| `Cadastro` | `/cadastro` | Público | Nome, e-mail e senha, com erros por campo; link na tela de Login |
| `Carrinho` | `/carrinho` | Usuário logado | Itens, quantidade, remoção, total, resumo e finalização |
| `MeusPedidos` | `/meus-pedidos` | Usuário logado | Pedidos do cliente, com situação, total e itens |

Sem sessão, `/carrinho` e `/meus-pedidos` levam ao login com `voltarPara`, e o usuário volta para a tela de origem depois de entrar ou de se cadastrar.

## 10. Execução local

Além dos scripts da versão 1.0, execute `database/04_modulo_compras.sql`. O passo a passo completo está no `README.md`.
