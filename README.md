# RetroGames

Loja web de jogos retrô usados: catálogo público, administração e Módulo de Compras (versão básica, C01 a C05).

Projeto integrador da disciplina Gestão do Ciclo de Vida da Aplicação (UNIFAL).

## Componentes

| Pasta | O que é |
| --- | --- |
| `RetroGames.Model` | Classes de modelo (uma por tabela), constantes e filtros |
| `RetroGames.Repository` | SQL parametrizado com ADO.NET e MySqlConnector, um Repository por tabela |
| `RetroGames.Services` | Regras de negócio, transações, `BusinessErrors` e ServiceModels |
| `RetroGames.WebApi.ApiModels` | Modelos de entrada e saída, envelope e `ResponseCodes` |
| `RetroGames.WebApi` | Controllers, validators, mappers, autenticação e tratamento global de erros |
| `RetroGames.WebApi.UnitTests` | Testes unitários (xUnit v3 e Moq), sem banco |
| `retrogames.web` | SPA em React + Vite + Bootstrap |
| `database` | Scripts SQL numerados, na ordem de execução |
| `docs` | Especificação atualizada e histórias da sprint |

O `RetroGamesMVC` é a prática guiada anterior da disciplina e não faz parte desta solução.

## Como executar

Pré-requisitos: .NET SDK 10, Node.js 22 ou mais novo e MySQL 8 em execução.

1. **Banco de dados.** No MySQL Workbench, execute na ordem:
   `database/01_criar_tabelas.sql`, `database/02_dados_exemplo.sql` e `database/04_modulo_compras.sql`.
   O `03_consultas_e_testes_integridade.sql` é só de conferência.
2. **Configuração.** Copie `.env.example` para `.env`, na raiz do repositório, e preencha a senha do MySQL
   e a senha do administrador inicial. O `.env` está no `.gitignore` e nunca é versionado.
3. **API.** `dotnet run --project RetroGames.WebApi` — responde em `http://localhost:5080`, com o Swagger em `/swagger`.
   Na primeira subida, a API cria o administrador com o e-mail e a senha do `.env`.
4. **Front-end.** `cd retrogames.web`, `npm install` e `npm run dev` — abre em `http://localhost:5173`.
   O Vite repassa `/api` para a API, então não há CORS.
5. **Testes.** `dotnet test`, na raiz.

## Uma compra, de ponta a ponta

1. Abra `http://localhost:5173`, escolha um jogo e clique em **Adicionar ao carrinho**.
2. Abra o **Carrinho**. Sem sessão, o site leva ao login; use **Criar conta** (C01).
3. De volta ao carrinho, confira o resumo e clique em **Finalizar compra** (C04).
4. O pedido aparece em **Meus pedidos** (C05), como Pendente, e o estoque do jogo diminui.

## Documentação

- [`docs/ESPECIFICACAO.md`](docs/ESPECIFICACAO.md): o que o Módulo de Compras acrescentou à especificação
  (endpoints, tabelas, regras, códigos de erro e rastreabilidade).
- [`docs/USER_STORIES.md`](docs/USER_STORIES.md): sprint do grupo, com histórias, critérios de aceite e tarefas.
- [`AGENTS.md`](AGENTS.md): regras do projeto para assistentes de IA.
