-- ============================================================================
-- INKFY — Script de Criação do Banco de Dados (MySQL 8.0)
-- Banco: inkfy_db | Motor: InnoDB | Charset: utf8mb4_unicode_ci | PKs: UUID
-- ============================================================================

CREATE DATABASE IF NOT EXISTS inkfy_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE inkfy_db;

-- ----------------------------------------------------------------------------
-- 1. TB_USUARIOS
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_USUARIOS (
    id              CHAR(36)                                NOT NULL,
    nome            VARCHAR(150)                            NOT NULL,
    email           VARCHAR(255)                            NOT NULL,
    senha_hash      VARCHAR(255)                            NOT NULL,
    data_nascimento DATE                                    NOT NULL,
    tipo_usuario    ENUM('CLIENTE', 'TATUADOR', 'AMBOS')    NOT NULL DEFAULT 'CLIENTE',
    aceite_lgpd     TINYINT(1)                              NOT NULL DEFAULT 0,
    ativo           TINYINT(1)                              NOT NULL DEFAULT 1,
    criado_em       DATETIME                                NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (id),
    UNIQUE KEY uq_usuarios_email (email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 2. TB_PERFIS_TATUADORES
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_PERFIS_TATUADORES (
    id                       CHAR(36)                        NOT NULL,
    usuario_id               CHAR(36)                        NOT NULL,
    nome_artistico           VARCHAR(120)                    NOT NULL,
    bio                      TEXT                            NULL,
    nome_estudio             VARCHAR(150)                    NULL,
    endereco_completo        VARCHAR(255)                    NOT NULL,
    latitude                 DECIMAL(10, 8)                  NOT NULL,
    longitude                DECIMAL(11, 8)                  NOT NULL,
    tipo_sinal               ENUM('PERCENTUAL', 'FIXO')      NOT NULL DEFAULT 'PERCENTUAL',
    valor_sinal              DECIMAL(10, 2)                  NOT NULL DEFAULT 30.00,
    prazo_cancelamento_horas INT                             NOT NULL DEFAULT 48,
    chave_pix                VARCHAR(150)                    NULL,
    nota_media               DECIMAL(3, 2)                   NOT NULL DEFAULT 0.00,
    total_avaliacoes         INT                             NOT NULL DEFAULT 0,

    PRIMARY KEY (id),
    UNIQUE KEY uq_perfis_tatuadores_usuario (usuario_id),
    KEY idx_perfis_tatuadores_geo (latitude, longitude),
    CONSTRAINT fk_perfis_tatuadores_usuario
        FOREIGN KEY (usuario_id) REFERENCES TB_USUARIOS (id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT chk_perfis_valor_sinal CHECK (valor_sinal >= 0),
    CONSTRAINT chk_perfis_prazo_cancelamento CHECK (prazo_cancelamento_horas >= 0),
    CONSTRAINT chk_perfis_nota_media CHECK (nota_media >= 0.00 AND nota_media <= 5.00)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 3. TB_DISPONIBILIDADE_AGENDA
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_DISPONIBILIDADE_AGENDA (
    id              CHAR(36)        NOT NULL,
    tatuador_id     CHAR(36)        NOT NULL,
    dia_semana      TINYINT         NULL COMMENT '0 = Domingo ... 6 = Sabado',
    data_especifica DATE            NULL,
    hora_inicio     TIME            NOT NULL,
    hora_fim        TIME            NOT NULL,
    bloqueado       TINYINT(1)      NOT NULL DEFAULT 0,
    motivo          VARCHAR(255)    NULL,

    PRIMARY KEY (id),
    KEY idx_disp_tatuador_dia (tatuador_id, dia_semana),
    KEY idx_disp_tatuador_data (tatuador_id, data_especifica),
    CONSTRAINT fk_disponibilidade_tatuador
        FOREIGN KEY (tatuador_id) REFERENCES TB_PERFIS_TATUADORES (id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT chk_disp_dia_semana CHECK (dia_semana IS NULL OR (dia_semana >= 0 AND dia_semana <= 6)),
    CONSTRAINT chk_disp_horario CHECK (hora_fim > hora_inicio)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 4. TB_ESTILOS
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_ESTILOS (
    id   CHAR(36)     NOT NULL,
    nome VARCHAR(80)  NOT NULL,

    PRIMARY KEY (id),
    UNIQUE KEY uq_estilos_nome (nome)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 5. TB_TATUADOR_ESTILOS
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_TATUADOR_ESTILOS (
    tatuador_id CHAR(36) NOT NULL,
    estilo_id   CHAR(36) NOT NULL,

    PRIMARY KEY (tatuador_id, estilo_id),
    KEY idx_tatuador_estilos_estilo (estilo_id),
    CONSTRAINT fk_tatuador_estilos_tatuador
        FOREIGN KEY (tatuador_id) REFERENCES TB_PERFIS_TATUADORES (id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_tatuador_estilos_estilo
        FOREIGN KEY (estilo_id) REFERENCES TB_ESTILOS (id)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 6. TB_PORTFOLIO
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_PORTFOLIO (
    id                 CHAR(36)        NOT NULL,
    tatuador_id        CHAR(36)        NOT NULL,
    estilo_id          CHAR(36)        NOT NULL,
    titulo             VARCHAR(150)    NOT NULL,
    url_imagem         VARCHAR(500)    NOT NULL,
    cicatrizada        TINYINT(1)      NOT NULL DEFAULT 0,
    eh_flash           TINYINT(1)      NOT NULL DEFAULT 0,
    preco_flash        DECIMAL(10, 2)  NULL,
    tamanho_cm         DECIMAL(5, 2)   NULL,
    disponivel_reserva TINYINT(1)      NOT NULL DEFAULT 0,
    criado_em          DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (id),
    KEY idx_portfolio_tatuador (tatuador_id),
    KEY idx_portfolio_estilo (estilo_id),
    KEY idx_portfolio_flash (eh_flash, disponivel_reserva),
    CONSTRAINT fk_portfolio_tatuador
        FOREIGN KEY (tatuador_id) REFERENCES TB_PERFIS_TATUADORES (id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_portfolio_estilo
        FOREIGN KEY (estilo_id) REFERENCES TB_ESTILOS (id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT chk_portfolio_preco_flash CHECK (preco_flash IS NULL OR preco_flash >= 0),
    CONSTRAINT chk_portfolio_tamanho CHECK (tamanho_cm IS NULL OR tamanho_cm > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 7. TB_CONVERSAS_CHAT
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_CONVERSAS_CHAT (
    id            CHAR(36) NOT NULL,
    cliente_id    CHAR(36) NOT NULL,
    tatuador_id   CHAR(36) NOT NULL,
    criado_em     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    atualizado_em DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,

    PRIMARY KEY (id),
    UNIQUE KEY uq_conversa_cliente_tatuador (cliente_id, tatuador_id),
    KEY idx_conversa_tatuador (tatuador_id),
    CONSTRAINT fk_conversa_cliente
        FOREIGN KEY (cliente_id) REFERENCES TB_USUARIOS (id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_conversa_tatuador
        FOREIGN KEY (tatuador_id) REFERENCES TB_PERFIS_TATUADORES (id)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 8. TB_MENSAGENS_CHAT
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_MENSAGENS_CHAT (
    id                   CHAR(36)                                           NOT NULL,
    conversa_id          CHAR(36)                                           NOT NULL,
    remetente_id         CHAR(36)                                           NOT NULL,
    tipo_mensagem        ENUM('TEXTO', 'IMAGEM', 'PROPOSTA_ORCAMENTO')      NOT NULL DEFAULT 'TEXTO',
    conteudo             TEXT                                               NULL,
    url_anexo            VARCHAR(500)                                       NULL,
    valor_total_proposta DECIMAL(10, 2)                                     NULL,
    valor_sinal_proposta DECIMAL(10, 2)                                     NULL,
    data_sugerida        DATETIME                                           NULL,
    duracao_minutos      INT                                                NULL,
    lida                 TINYINT(1)                                         NOT NULL DEFAULT 0,
    enviada_em           DATETIME                                           NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (id),
    KEY idx_mensagens_conversa_data (conversa_id, enviada_em),
    KEY idx_mensagens_remetente (remetente_id),
    CONSTRAINT fk_mensagens_conversa
        FOREIGN KEY (conversa_id) REFERENCES TB_CONVERSAS_CHAT (id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_mensagens_remetente
        FOREIGN KEY (remetente_id) REFERENCES TB_USUARIOS (id)
        ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 9. TB_AGENDAMENTOS
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_AGENDAMENTOS (
    id                       CHAR(36)       NOT NULL,
    cliente_id               CHAR(36)       NOT NULL,
    tatuador_id              CHAR(36)       NOT NULL,
    flash_id                 CHAR(36)       NULL,
    data_hora_inicio         DATETIME       NOT NULL,
    data_hora_fim            DATETIME       NOT NULL,
    valor_total              DECIMAL(10, 2) NOT NULL,
    valor_sinal              DECIMAL(10, 2) NOT NULL,
    status                   ENUM(
                                'PRE_RESERVA',
                                'CONFIRMADO',
                                'CONCLUIDO',
                                'CANCELADO_REEMBOLSADO',
                                'CANCELADO_RETIDO',
                                'NO_SHOW'
                             )              NOT NULL DEFAULT 'PRE_RESERVA',
    expira_em                DATETIME       NULL,
    data_limite_cancelamento DATETIME       NOT NULL,
    observacoes              TEXT           NULL,
    criado_em                DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (id),
    KEY idx_agendamentos_tatuador_periodo (tatuador_id, data_hora_inicio, data_hora_fim),
    KEY idx_agendamentos_cliente (cliente_id),
    KEY idx_agendamentos_status_expira (status, expira_em),
    CONSTRAINT fk_agendamentos_cliente
        FOREIGN KEY (cliente_id) REFERENCES TB_USUARIOS (id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_agendamentos_tatuador
        FOREIGN KEY (tatuador_id) REFERENCES TB_PERFIS_TATUADORES (id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_agendamentos_flash
        FOREIGN KEY (flash_id) REFERENCES TB_PORTFOLIO (id)
        ON DELETE SET NULL ON UPDATE CASCADE,
    CONSTRAINT chk_agendamentos_periodo CHECK (data_hora_fim > data_hora_inicio),
    CONSTRAINT chk_agendamentos_valores CHECK (valor_total >= 0 AND valor_sinal >= 0 AND valor_sinal <= valor_total)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 10. TB_TRANSACOES_PAGAMENTO
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_TRANSACOES_PAGAMENTO (
    id             CHAR(36)                                         NOT NULL,
    agendamento_id CHAR(36)                                         NOT NULL,
    gateway_tx_id  VARCHAR(150)                                     NULL,
    metodo         ENUM('PIX', 'CARTAO')                            NOT NULL DEFAULT 'PIX',
    valor          DECIMAL(10, 2)                                   NOT NULL,
    status         ENUM('PENDENTE', 'PAGO', 'ESTORNADO', 'RETIDO')  NOT NULL DEFAULT 'PENDENTE',
    qr_code_pix    TEXT                                             NULL,
    pago_em        DATETIME                                         NULL,

    PRIMARY KEY (id),
    KEY idx_transacoes_agendamento (agendamento_id),
    KEY idx_transacoes_gateway (gateway_tx_id),
    CONSTRAINT fk_transacoes_agendamento
        FOREIGN KEY (agendamento_id) REFERENCES TB_AGENDAMENTOS (id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT chk_transacoes_valor CHECK (valor > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 11. TB_EVENTOS_RELAMPAGO
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_EVENTOS_RELAMPAGO (
    id                  CHAR(36)       NOT NULL,
    tatuador_id         CHAR(36)       NOT NULL,
    titulo              VARCHAR(150)   NOT NULL,
    descricao           TEXT           NULL,
    data_hora_sessao    DATETIME       NOT NULL,
    percentual_desconto DECIMAL(5, 2)  NOT NULL,
    ativo               TINYINT(1)     NOT NULL DEFAULT 1,
    criado_em           DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (id),
    KEY idx_eventos_tatuador_ativo (tatuador_id, ativo, data_hora_sessao),
    CONSTRAINT fk_eventos_tatuador
        FOREIGN KEY (tatuador_id) REFERENCES TB_PERFIS_TATUADORES (id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT chk_eventos_desconto CHECK (percentual_desconto > 0 AND percentual_desconto <= 100)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 12. TB_LANCAMENTOS_FINANCEIROS
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_LANCAMENTOS_FINANCEIROS (
    id               CHAR(36)                     NOT NULL,
    tatuador_id      CHAR(36)                     NOT NULL,
    agendamento_id   CHAR(36)                     NULL,
    tipo             ENUM('RECEITA', 'DESPESA')   NOT NULL,
    categoria        VARCHAR(100)                 NOT NULL,
    descricao        VARCHAR(255)                 NULL,
    valor            DECIMAL(10, 2)               NOT NULL,
    data_competencia DATE                         NOT NULL,

    PRIMARY KEY (id),
    KEY idx_lancamentos_tatuador_data (tatuador_id, data_competencia),
    KEY idx_lancamentos_agendamento (agendamento_id),
    CONSTRAINT fk_lancamentos_tatuador
        FOREIGN KEY (tatuador_id) REFERENCES TB_PERFIS_TATUADORES (id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_lancamentos_agendamento
        FOREIGN KEY (agendamento_id) REFERENCES TB_AGENDAMENTOS (id)
        ON DELETE SET NULL ON UPDATE CASCADE,
    CONSTRAINT chk_lancamentos_valor CHECK (valor > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ----------------------------------------------------------------------------
-- 13. TB_AVALIACOES
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS TB_AVALIACOES (
    id                   CHAR(36)     NOT NULL,
    agendamento_id       CHAR(36)     NOT NULL,
    cliente_id           CHAR(36)     NOT NULL,
    tatuador_id          CHAR(36)     NOT NULL,
    nota                 TINYINT      NOT NULL,
    comentario           TEXT         NULL,
    url_foto_cicatrizada VARCHAR(500) NULL,
    criado_em            DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,

    PRIMARY KEY (id),
    UNIQUE KEY uq_avaliacoes_agendamento (agendamento_id),
    KEY idx_avaliacoes_tatuador (tatuador_id),
    CONSTRAINT fk_avaliacoes_agendamento
        FOREIGN KEY (agendamento_id) REFERENCES TB_AGENDAMENTOS (id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_avaliacoes_cliente
        FOREIGN KEY (cliente_id) REFERENCES TB_USUARIOS (id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_avaliacoes_tatuador
        FOREIGN KEY (tatuador_id) REFERENCES TB_PERFIS_TATUADORES (id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT chk_avaliacoes_nota CHECK (nota >= 1 AND nota <= 5)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
