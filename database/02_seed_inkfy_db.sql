-- ============================================================================
-- INKFY — Seed Inicial (Estilos Oficiais + Dados de Exemplo para Testes)
-- ============================================================================

USE inkfy_db;

-- ----------------------------------------------------------------------------
-- 1. Estilos Artísticos Oficiais (RF03)
-- ----------------------------------------------------------------------------
INSERT IGNORE INTO TB_ESTILOS (id, nome) VALUES
('11111111-1111-1111-1111-111111111101', 'Fineline'),
('11111111-1111-1111-1111-111111111102', 'Blackwork'),
('11111111-1111-1111-1111-111111111103', 'Old School'),
('11111111-1111-1111-1111-111111111104', 'Realismo'),
('11111111-1111-1111-1111-111111111105', 'Geométrico'),
('11111111-1111-1111-1111-111111111106', 'Neo Tradicional');

-- ----------------------------------------------------------------------------
-- 2. Usuários de Exemplo (maiores de 18 anos + aceite LGPD)
-- Nota: senha_hash abaixo é apenas placeholder para testes de banco.
-- ----------------------------------------------------------------------------
INSERT IGNORE INTO TB_USUARIOS (id, nome, email, senha_hash, data_nascimento, tipo_usuario, aceite_lgpd, ativo) VALUES
('22222222-2222-2222-2222-222222222201', 'Lucas Cliente Teste', 'cliente@inkfy.dev', '$2a$11$placeholderhashclienteteste0000000000000000000000000000', '1998-05-15', 'CLIENTE', 1, 1),
('22222222-2222-2222-2222-222222222202', 'Marina Tatuadora Teste', 'tatuadora@inkfy.dev', '$2a$11$placeholderhashtatuadora000000000000000000000000000000', '1995-09-20', 'AMBOS', 1, 1);

-- ----------------------------------------------------------------------------
-- 3. Perfil de Tatuador de Exemplo (Savassi, Belo Horizonte - MG)
-- ----------------------------------------------------------------------------
INSERT IGNORE INTO TB_PERFIS_TATUADORES (
    id, usuario_id, nome_artistico, bio, nome_estudio,
    endereco_completo, latitude, longitude,
    tipo_sinal, valor_sinal, prazo_cancelamento_horas, chave_pix,
    nota_media, total_avaliacoes
) VALUES (
    '33333333-3333-3333-3333-333333333301',
    '22222222-2222-2222-2222-222222222202',
    'Marina Ink',
    'Especialista em Fineline e Blackwork autoral em BH.',
    'Studio Savassi Ink',
    'Av. Getúlio Vargas, 1200 - Savassi, Belo Horizonte - MG',
    -19.93752400,
    -43.93471200,
    'PERCENTUAL',
    30.00,
    48,
    'marina@inkfy.dev',
    5.00,
    1
);

-- ----------------------------------------------------------------------------
-- 4. Associação Tatuador x Estilos
-- ----------------------------------------------------------------------------
INSERT IGNORE INTO TB_TATUADOR_ESTILOS (tatuador_id, estilo_id) VALUES
('33333333-3333-3333-3333-333333333301', '11111111-1111-1111-1111-111111111101'),
('33333333-3333-3333-3333-333333333301', '11111111-1111-1111-1111-111111111102');

-- ----------------------------------------------------------------------------
-- 5. Grade Semanal de Disponibilidade (Terça a Sábado, 10h às 19h)
-- ----------------------------------------------------------------------------
INSERT IGNORE INTO TB_DISPONIBILIDADE_AGENDA (id, tatuador_id, dia_semana, data_especifica, hora_inicio, hora_fim, bloqueado, motivo) VALUES
('44444444-4444-4444-4444-444444444402', '33333333-3333-3333-3333-333333333301', 2, NULL, '10:00:00', '19:00:00', 0, NULL),
('44444444-4444-4444-4444-444444444403', '33333333-3333-3333-3333-333333333301', 3, NULL, '10:00:00', '19:00:00', 0, NULL),
('44444444-4444-4444-4444-444444444404', '33333333-3333-3333-3333-333333333301', 4, NULL, '10:00:00', '19:00:00', 0, NULL),
('44444444-4444-4444-4444-444444444405', '33333333-3333-3333-3333-333333333301', 5, NULL, '10:00:00', '19:00:00', 0, NULL),
('44444444-4444-4444-4444-444444444406', '33333333-3333-3333-3333-333333333301', 6, NULL, '10:00:00', '18:00:00', 0, NULL);

-- ----------------------------------------------------------------------------
-- 6. Portfólio + Flash Autoral de Exemplo
-- ----------------------------------------------------------------------------
INSERT IGNORE INTO TB_PORTFOLIO (
    id, tatuador_id, estilo_id, titulo, url_imagem,
    cicatrizada, eh_flash, preco_flash, tamanho_cm, disponivel_reserva
) VALUES (
    '55555555-5555-5555-5555-555555555501',
    '33333333-3333-3333-3333-333333333301',
    '11111111-1111-1111-1111-111111111101',
    'Ramo Botânico Fineline',
    'https://res.cloudinary.com/demo/image/upload/sample.jpg',
    0, 1, 350.00, 12.00, 1
);

-- ----------------------------------------------------------------------------
-- 7. Lançamentos Financeiros de Exemplo (DRE de Bancada)
-- ----------------------------------------------------------------------------
INSERT IGNORE INTO TB_LANCAMENTOS_FINANCEIROS (
    id, tatuador_id, agendamento_id, tipo, categoria, descricao, valor, data_competencia
) VALUES
('66666666-6666-6666-6666-666666666601', '33333333-3333-3333-3333-333333333301', NULL, 'RECEITA', 'Sessão', 'Sessão Fineline - Cliente Exemplo', 600.00, CURDATE()),
('66666666-6666-6666-6666-666666666602', '33333333-3333-3333-3333-333333333301', NULL, 'DESPESA', 'Insumos', 'Cartuchos RL, tinta preta e luvas nitrílicas', 145.50, CURDATE());
