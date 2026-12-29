SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-127: tipo de anexo "Calculadora de risco (aplicável T&T)" na aba Risco-DRMS (reunião de 18/11)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-127_anexo_calculadora_risco.sql
-- Opcional: não é cobrado ao finalizar a aba (o HUB confere e pede nos comentários quando a classificação exigir).
-- Só inclui o tipo quando ele não existe; não altera os outros tipos nem os anexos gravados.
-- Pré-requisitos: Scripts/HUB/01, o 10 (MUD-45), o 11 (MUD-32) e o 24 (MUD-96, aba RISCO).
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-127_rollback_anexo_calculadora_risco.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunityAnexoCategoria', N'U') IS NULL OR COL_LENGTH(N'HUB.HUBOpportunityAnexoCategoria', N'Aba') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunityAnexoCategoria com a coluna Aba (scripts 10, 11 e 24). Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;
INSERT INTO [HUB].[HUBOpportunityAnexoCategoria] ([Codigo], [Nome], [Obrigatoria], [Ordem], [Ativa], [Teste], [Aba])
SELECT N'RSC_CALCULADORA_RISCO', N'Calculadora de risco (aplicável T&T)', 0, 260, 1, 0, N'RISCO'
WHERE NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityAnexoCategoria] WHERE [Codigo] = N'RSC_CALCULADORA_RISCO');
PRINT N'MUD-127: tipos de anexo incluídos: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));
COMMIT TRANSACTION;
GO

-- Conferência: 1 linha ok.
SELECT c.[Codigo], c.[Nome], CASE WHEN c.[Ativa] = 1 AND c.[Aba] = N'RISCO' THEN N'ok' ELSE N'DIVERGE' END AS Situacao
FROM (SELECT N'RSC_CALCULADORA_RISCO' AS Codigo) e
LEFT JOIN [HUB].[HUBOpportunityAnexoCategoria] c ON c.[Codigo] = e.[Codigo];
GO

SET NOEXEC OFF;
GO
