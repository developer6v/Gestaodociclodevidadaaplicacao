-- RetroGames · Aula 1, etapa 4: dados de exemplo.
-- Execute logo depois do 01_criar_tabelas.sql. Não insere usuários: o administrador é criado pela API.

USE retrogames;

INSERT INTO tb_condicao_jogo (co_condicao_jogo, ds_condicao_jogo) VALUES
    (1, 'Novo'),
    (2, 'Usado'),
    (3, 'Recondicionado');

INSERT INTO tb_perfil (co_perfil, ds_perfil) VALUES
    (1, 'Administrador'),
    (2, 'Cliente');

INSERT INTO tb_plataforma (co_seq_plataforma, no_plataforma, no_fabricante, nu_ano_lancamento) VALUES
    (1, 'Super Nintendo', 'Nintendo', 1990),
    (2, 'Mega Drive', 'Sega', 1988),
    (3, 'PlayStation', 'Sony', 1994),
    (4, 'Nintendo 64', 'Nintendo', 1996),
    (5, 'Master System', 'Sega', 1985),
    (6, 'Game Boy', 'Nintendo', 1989),
    (7, 'Atari 2600', 'Atari', 1977);  -- plataforma sem jogos, para a contagem com zero

INSERT INTO tb_genero (co_seq_genero, no_genero) VALUES
    (1, 'Ação'),
    (2, 'Aventura'),
    (3, 'Plataforma'),
    (4, 'RPG'),
    (5, 'Corrida'),
    (6, 'Luta'),
    (7, 'Esporte'),
    (8, 'Puzzle'),
    (9, 'Tiro');

INSERT INTO tb_jogo (co_seq_jogo, no_jogo, ds_jogo, nu_ano_lancamento, vl_preco, qt_estoque, st_ativo, dt_cadastro, co_plataforma, co_condicao_jogo) VALUES
    (1,  'Super Mario World', 'Cartucho original com bateria de save trocada. Acompanha caixa protetora.', 1990, 189.90, 5, TRUE, UTC_TIMESTAMP(), 1, 2),
    (2,  'The Legend of Zelda: A Link to the Past', 'Cartucho em ótimo estado, etiqueta sem rasgos e save funcionando.', 1991, 249.90, 3, TRUE, UTC_TIMESTAMP(), 1, 2),
    (3,  'Donkey Kong Country', 'Cartucho limpo e testado, com manual.', 1994, 159.90, 4, TRUE, UTC_TIMESTAMP(), 1, 3),
    (4,  'Super Metroid', 'Edição americana, cartucho com marcas leves de uso.', 1994, 329.90, 2, TRUE, UTC_TIMESTAMP(), 1, 2),
    (5,  'Chrono Trigger', 'Cartucho recondicionado, bateria nova e contatos limpos.', 1995, 549.90, 1, TRUE, UTC_TIMESTAMP(), 1, 3),
    (6,  'Top Gear', NULL, 1992, 99.90, 8, TRUE, UTC_TIMESTAMP(), 1, 2),
    (7,  'Sonic the Hedgehog', 'Cartucho com caixa e manual originais.', 1991, 129.90, 6, TRUE, UTC_TIMESTAMP(), 2, 2),
    (8,  'Streets of Rage 2', 'Cartucho testado, etiqueta conservada.', 1992, 179.90, 3, TRUE, UTC_TIMESTAMP(), 2, 2),
    (9,  'Mortal Kombat II', 'Cartucho com caixa, sem manual.', 1994, 149.90, 0, TRUE, UTC_TIMESTAMP(), 2, 2),   -- estoque zero
    (10, 'Altered Beast', NULL, 1988, 89.90, 7, TRUE, UTC_TIMESTAMP(), 2, 2),
    (11, 'Crash Bandicoot', 'Disco sem riscos, com encarte e caixa.', 1996, 119.90, 5, TRUE, UTC_TIMESTAMP(), 3, 2),
    (12, 'Final Fantasy VII', 'Edição com três discos, caixa dupla e manual.', 1997, 299.90, 2, TRUE, UTC_TIMESTAMP(), 3, 2),
    (13, 'Gran Turismo', 'Disco polido e testado.', 1997, 79.90, 10, TRUE, UTC_TIMESTAMP(), 3, 3),
    (14, 'Tekken 3', 'Lacrado de fábrica.', 1998, 219.90, 2, TRUE, UTC_TIMESTAMP(), 3, 1),
    (15, 'Metal Gear Solid', 'Dois discos, encarte completo.', 1998, 259.90, 3, TRUE, UTC_TIMESTAMP(), 3, 2),
    (16, 'Super Mario 64', 'Cartucho cinza original, testado.', 1996, 279.90, 4, TRUE, UTC_TIMESTAMP(), 4, 2),
    (17, 'The Legend of Zelda: Ocarina of Time', 'Cartucho dourado, edição de colecionador.', 1998, 449.90, 1, TRUE, UTC_TIMESTAMP(), 4, 2),
    (18, 'Mario Kart 64', 'Cartucho com caixa de papelão original.', 1996, 239.90, 3, TRUE, UTC_TIMESTAMP(), 4, 2),
    (19, 'GoldenEye 007', 'Cartucho com etiqueta desgastada, funcionando.', 1997, 169.90, 2, FALSE, UTC_TIMESTAMP(), 4, 2), -- inativo
    (20, 'Alex Kidd in Miracle World', 'Cartucho nacional, com caixa.', 1986, 109.90, 4, TRUE, UTC_TIMESTAMP(), 5, 2),
    (21, 'Phantasy Star', 'Cartucho com bateria nova.', 1987, 199.90, 2, TRUE, UTC_TIMESTAMP(), 5, 3),
    (22, 'Tetris', 'Cartucho solto, testado.', 1989, 69.90, 9, TRUE, UTC_TIMESTAMP(), 6, 2),
    (23, 'Pokémon Red', 'Cartucho original com save funcionando.', 1996, 229.90, 3, TRUE, UTC_TIMESTAMP(), 6, 2),
    (24, 'International Superstar Soccer Deluxe', NULL, 1995, 139.90, 5, TRUE, UTC_TIMESTAMP(), 1, 2);

INSERT INTO tb_jogo_genero (co_jogo, co_genero) VALUES
    (1, 3), (1, 2),
    (2, 2), (2, 1), (2, 4),
    (3, 3),
    (4, 1), (4, 2),
    (5, 4),
    (6, 5),
    (7, 3), (7, 1),
    (8, 1), (8, 6),
    (9, 6),
    (10, 1),
    (11, 3),
    (12, 4),
    (13, 5),
    (14, 6),
    (15, 1), (15, 2),
    (16, 3), (16, 2),
    (17, 2), (17, 1), (17, 4),
    (18, 5),
    (19, 9), (19, 1),
    (20, 3),
    (21, 4),
    (22, 8),
    (23, 4), (23, 2),
    (24, 7);
