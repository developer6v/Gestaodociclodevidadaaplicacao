-- RetroGames · Desafio: Módulo de Compras (C04 e C05).
-- Script novo: os anteriores já foram executados e não são alterados (AGENTS.md, Banco de dados).
-- Mesma convenção de nomes (Espec. 4.1) e nenhuma regra no banco (Espec. 4.3).

USE retrogames;

CREATE TABLE tb_situacao_pedido (
    co_situacao_pedido INT NOT NULL,
    ds_situacao_pedido VARCHAR(40) NOT NULL,
    CONSTRAINT pk_situacao_pedido PRIMARY KEY (co_situacao_pedido),
    CONSTRAINT uq_situacao_pedido_descricao UNIQUE (ds_situacao_pedido)
);

INSERT INTO tb_situacao_pedido (co_situacao_pedido, ds_situacao_pedido) VALUES
    (1, 'Pendente'),
    (2, 'Pago'),
    (3, 'Enviado'),
    (4, 'Cancelado');

CREATE TABLE tb_pedido (
    co_seq_pedido INT NOT NULL AUTO_INCREMENT,
    dt_pedido DATETIME NOT NULL,           -- data e hora em UTC
    vl_total DECIMAL(10,2) NOT NULL,       -- calculado no PedidoService
    co_usuario INT NOT NULL,
    co_situacao_pedido INT NOT NULL,
    CONSTRAINT pk_pedido PRIMARY KEY (co_seq_pedido),
    CONSTRAINT fk_pedido_usuario FOREIGN KEY (co_usuario) REFERENCES tb_usuario (co_seq_usuario),
    CONSTRAINT fk_pedido_situacao_pedido FOREIGN KEY (co_situacao_pedido) REFERENCES tb_situacao_pedido (co_situacao_pedido),
    INDEX ix_pedido_usuario_data (co_usuario, dt_pedido)
);

CREATE TABLE tb_item_pedido (
    co_seq_item_pedido INT NOT NULL AUTO_INCREMENT,
    qt_item INT NOT NULL,
    vl_unitario DECIMAL(10,2) NOT NULL,    -- preço do jogo no momento da compra
    co_pedido INT NOT NULL,
    co_jogo INT NOT NULL,
    CONSTRAINT pk_item_pedido PRIMARY KEY (co_seq_item_pedido),
    CONSTRAINT fk_item_pedido_pedido FOREIGN KEY (co_pedido) REFERENCES tb_pedido (co_seq_pedido),
    CONSTRAINT fk_item_pedido_jogo FOREIGN KEY (co_jogo) REFERENCES tb_jogo (co_seq_jogo),
    CONSTRAINT uq_item_pedido_pedido_jogo UNIQUE (co_pedido, co_jogo)  -- um jogo aparece uma só vez em cada pedido
);
