-- RetroGames · Aula 1, etapa 5: consultas do catálogo e testes de integridade.
-- Estas consultas usam JOIN porque são de conferência, no Workbench.
-- Na aplicação, cada consulta do Repository lê uma única tabela (Espec. 3.1).

USE retrogames;

-- 1. Catálogo: jogos ativos com o nome da plataforma e a descrição da condição, por nome.
SELECT j.co_seq_jogo, j.no_jogo, p.no_plataforma, c.ds_condicao_jogo, j.vl_preco, j.qt_estoque
FROM tb_jogo j
JOIN tb_plataforma p ON p.co_seq_plataforma = j.co_plataforma
JOIN tb_condicao_jogo c ON c.co_condicao_jogo = j.co_condicao_jogo
WHERE j.st_ativo = TRUE
ORDER BY j.no_jogo;

-- 2. Gêneros de um jogo informado (jogo 2).
SELECT g.co_seq_genero, g.no_genero
FROM tb_jogo_genero jg
JOIN tb_genero g ON g.co_seq_genero = jg.co_genero
WHERE jg.co_jogo = 2
ORDER BY g.no_genero;

-- 3. Jogos de um gênero informado (gênero 4, RPG).
SELECT j.co_seq_jogo, j.no_jogo
FROM tb_jogo_genero jg
JOIN tb_jogo j ON j.co_seq_jogo = jg.co_jogo
WHERE jg.co_genero = 4
ORDER BY j.no_jogo;

-- 4. Quantidade de jogos por plataforma, incluindo as plataformas sem jogos (LEFT JOIN).
SELECT p.no_plataforma, COUNT(j.co_seq_jogo) AS qt_jogos
FROM tb_plataforma p
LEFT JOIN tb_jogo j ON j.co_plataforma = p.co_seq_plataforma
GROUP BY p.co_seq_plataforma, p.no_plataforma
ORDER BY p.no_plataforma;

-- 5. Busca por parte do nome, com 5 itens por página (página 1 e página 2).
SELECT co_seq_jogo, no_jogo FROM tb_jogo WHERE no_jogo LIKE '%a%' ORDER BY no_jogo LIMIT 5 OFFSET 0;
SELECT co_seq_jogo, no_jogo FROM tb_jogo WHERE no_jogo LIKE '%a%' ORDER BY no_jogo LIMIT 5 OFFSET 5;

-- Conferências da etapa 4.
SELECT (SELECT COUNT(*) FROM tb_plataforma) AS plataformas,
       (SELECT COUNT(*) FROM tb_genero) AS generos,
       (SELECT COUNT(*) FROM tb_jogo) AS jogos,
       (SELECT COUNT(*) FROM tb_usuario) AS usuarios;

-- Nenhum jogo sem gênero (deve voltar vazio).
SELECT j.co_seq_jogo, j.no_jogo
FROM tb_jogo j
LEFT JOIN tb_jogo_genero jg ON jg.co_jogo = j.co_seq_jogo
WHERE jg.co_jogo IS NULL;

-- ---------------------------------------------------------------------------
-- Testes de integridade. Execute um a um; o resultado esperado está no comentário.
-- ---------------------------------------------------------------------------

-- Jogo com co_plataforma inexistente → esperado: erro 1452 (chave estrangeira).
-- INSERT INTO tb_jogo (no_jogo, nu_ano_lancamento, vl_preco, qt_estoque, dt_cadastro, co_plataforma, co_condicao_jogo)
-- VALUES ('Teste FK', 1990, 10.00, 1, UTC_TIMESTAMP(), 999, 1);

-- Plataforma com nome já cadastrado → esperado: erro 1062 (UNIQUE).
-- INSERT INTO tb_plataforma (no_plataforma, no_fabricante, nu_ano_lancamento) VALUES ('Super Nintendo', 'Nintendo', 1990);

-- Excluir plataforma que possui jogos → esperado: erro 1451 (chave estrangeira).
-- DELETE FROM tb_plataforma WHERE co_seq_plataforma = 1;

-- Jogo com no_jogo nulo → esperado: erro 1048 (NOT NULL).
-- INSERT INTO tb_jogo (no_jogo, nu_ano_lancamento, vl_preco, qt_estoque, dt_cadastro, co_plataforma, co_condicao_jogo)
-- VALUES (NULL, 1990, 10.00, 1, UTC_TIMESTAMP(), 1, 1);

-- Jogo com vl_preco igual a 0 → esperado: ACEITO pelo banco. A regra fica no Service (RN06).
-- INSERT INTO tb_jogo (no_jogo, nu_ano_lancamento, vl_preco, qt_estoque, dt_cadastro, co_plataforma, co_condicao_jogo)
-- VALUES ('Teste preco zero', 1990, 0.00, 1, UTC_TIMESTAMP(), 1, 1);
-- Limpeza do dado de teste:
-- DELETE FROM tb_jogo WHERE no_jogo = 'Teste preco zero';
