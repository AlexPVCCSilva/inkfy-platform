-- ============================================================================
-- INKFY — Queries de Validação do Banco (Execute após 01_schema e 02_seed)
-- ============================================================================

USE inkfy_db;

-- 1. Confirmar que todas as 13 tabelas foram criadas com motor InnoDB e utf8mb4_unicode_ci
SELECT
    TABLE_NAME AS tabela,
    ENGINE AS motor,
    TABLE_COLLATION AS collation
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = 'inkfy_db'
ORDER BY TABLE_NAME;

-- 2. Conferir os 6 estilos artísticos oficiais
SELECT id, nome FROM TB_ESTILOS ORDER BY nome;

-- 3. Testar busca geolocalizada por raio (ST_Distance_Sphere em km)
-- Ponto de referência: Praça da Liberdade, BH (-19.9320, -43.9380)
SELECT
    p.nome_artistico,
    p.nome_estudio,
    ROUND(
        ST_Distance_Sphere(
            POINT(p.longitude, p.latitude),
            POINT(-43.9380, -19.9320)
        ) / 1000,
        2
    ) AS distancia_km
FROM TB_PERFIS_TATUADORES p
ORDER BY distancia_km ASC;

-- 4. Testar apuração do DRE de Bancada (Faturamento Bruto, Custos, Lucro Líquido)
SELECT
    p.nome_artistico,
    COALESCE(SUM(CASE WHEN l.tipo = 'RECEITA' THEN l.valor ELSE 0 END), 0) AS faturamento_bruto,
    COALESCE(SUM(CASE WHEN l.tipo = 'DESPESA' THEN l.valor ELSE 0 END), 0) AS custos_bancada,
    COALESCE(SUM(CASE WHEN l.tipo = 'RECEITA' THEN l.valor ELSE -l.valor END), 0) AS lucro_liquido
FROM TB_PERFIS_TATUADORES p
LEFT JOIN TB_LANCAMENTOS_FINANCEIROS l ON l.tatuador_id = p.id
GROUP BY p.id, p.nome_artistico;
