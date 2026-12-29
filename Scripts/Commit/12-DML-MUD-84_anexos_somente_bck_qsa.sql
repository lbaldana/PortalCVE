SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-84: documentos do BCK somente com os tipos BCK e QSA
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-84_anexos_somente_bck_qsa.sql
-- Pré-requisito: Scripts/HUB/mudancas/MUD-32_anexos_categorias.sql (colunas Aba e Responsavel e os 5 tipos do BCK).
--
-- O que faz em HUB.HUBOpportunityAnexoCategoria:
--   1. BCK_SRM_APROVADO, BCK_RESULTADO_DCCS e BCK_ACOES_DCCS ficam com Ativa = 0 (saem da tela).
--   2. BCK_BCKS passa a se chamar BCK (Ordem 10) e BCK_QSA_EMPRESAS passa a se chamar QSA (Ordem 20), ambos ativos.
--   Nenhuma linha é apagada; anexos já gravados nos tipos desativados continuam no banco.
--   Só atualiza o que está diferente: na segunda execução, 0 linhas.
--   Depois deste script, a conferência da MUD-32 mostra DIVERGE em BCK_BCKS e BCK_QSA_EMPRESAS (nome e ordem novos);
--   a conferência que vale é a do fim deste script.
-- Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunityAnexoCategoria', N'U') IS NULL
   OR COL_LENGTH(N'HUB.HUBOpportunityAnexoCategoria', N'Aba') IS NULL
   OR COL_LENGTH(N'HUB.HUBOpportunityAnexoCategoria', N'Responsavel') IS NULL
BEGIN
    RAISERROR(N'HUB.HUBOpportunityAnexoCategoria não existe ou está sem as colunas Aba e Responsavel. Rode o Scripts/HUB/mudancas/MUD-32_anexos_categorias.sql primeiro. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

-- ---------- Tipos do BCK ----------
SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- Nome e Ordem NULL = não mudam.
DECLARE @Alvo TABLE (Codigo NVARCHAR(50) PRIMARY KEY, Nome NVARCHAR(200) NULL, Ordem INT NULL, Ativa BIT NOT NULL);
INSERT INTO @Alvo (Codigo, Nome, Ordem, Ativa) VALUES
    (N'BCK_SRM_APROVADO',   NULL,   NULL, 0),
    (N'BCK_RESULTADO_DCCS', NULL,   NULL, 0),
    (N'BCK_ACOES_DCCS',     NULL,   NULL, 0),
    (N'BCK_BCKS',           N'BCK', 10,   1),
    (N'BCK_QSA_EMPRESAS',   N'QSA', 20,   1);

UPDATE c
SET c.Nome         = ISNULL(a.Nome, c.Nome),
    c.Ordem        = ISNULL(a.Ordem, c.Ordem),
    c.Ativa        = a.Ativa,
    c.ModifiedDate = SYSUTCDATETIME()
FROM [HUB].[HUBOpportunityAnexoCategoria] c
JOIN @Alvo a ON a.Codigo = c.Codigo
WHERE c.Ativa <> a.Ativa
   OR (a.Nome IS NOT NULL AND c.Nome COLLATE Latin1_General_BIN <> a.Nome COLLATE Latin1_General_BIN)
   OR (a.Ordem IS NOT NULL AND c.Ordem <> a.Ordem);
PRINT N'MUD-84: tipos atualizados: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

IF EXISTS (SELECT 1 FROM @Alvo a WHERE NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityAnexoCategoria] c WHERE c.Codigo = a.Codigo))
    PRINT N'MUD-84: atenção, falta tipo do BCK (ver FALTA na conferência). Rode a MUD-32 e depois este script de novo.';

COMMIT TRANSACTION;
GO

-- ---------- Conferência ----------
-- 5 linhas: BCK e QSA ativos (Ordem 10 e 20); os outros 3 inativos. Situacao = ok, DIVERGE ou FALTA.
SELECT e.Codigo, c.Nome, c.Ordem, c.Ativa, c.Obrigatoria,
       CASE WHEN c.Id IS NULL THEN N'FALTA'
            WHEN e.Ativa = 1 AND c.Ativa = 1 AND c.Nome = e.Nome AND c.Ordem = e.Ordem THEN N'ok'
            WHEN e.Ativa = 0 AND c.Ativa = 0 THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (N'BCK_BCKS', N'BCK', 10, 1),
             (N'BCK_QSA_EMPRESAS', N'QSA', 20, 1),
             (N'BCK_SRM_APROVADO', NULL, NULL, 0),
             (N'BCK_RESULTADO_DCCS', NULL, NULL, 0),
             (N'BCK_ACOES_DCCS', NULL, NULL, 0)
     ) e (Codigo, Nome, Ordem, Ativa)
LEFT JOIN [HUB].[HUBOpportunityAnexoCategoria] c ON c.Codigo = e.Codigo
ORDER BY e.Ativa DESC, ISNULL(e.Ordem, 999), e.Codigo;
GO

PRINT N'MUD-84 concluído.';
GO
SET NOEXEC OFF;
GO
