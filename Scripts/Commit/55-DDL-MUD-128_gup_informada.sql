SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-128: coluna GupInformada (aba KYC-BCK, "GUP correta (se divergente)"; reunião de 18/11)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-128_gup_informada.sql
-- GUP que o Executivo (ou a Central) considera correta quando a do cadastro do cliente está desatualizada. Opcional; o HUB valida e pede
-- a alteração no portal de clientes. Não altera o GUP do cadastro nem o GUP gravado na solicitação.
-- Não altera dados. Rodar ANTES de publicar a API (a API nova lê a coluna).
-- Pré-requisitos: Scripts/HUB/01.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-128_rollback_gup_informada.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities. Rode antes o Scripts/HUB/01. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'GupInformada') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [GupInformada] NVARCHAR(255) NULL;
COMMIT TRANSACTION;
GO

-- A função de acesso usa SELECT O.*: recompilar para incluir a coluna nova (não altera dados)
IF OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess') IS NOT NULL
    EXEC sys.sp_refreshsqlmodule N'HUB.fn_GetOpportunitiesByUserAccess';
GO

-- Conferência: 1 linha ok.
SELECT N'HUB.HUBOpportunities.GupInformada' AS Item,
       CASE WHEN c.max_length = 510 AND c.is_nullable = 1 THEN N'ok' WHEN c.column_id IS NULL THEN N'FALTA' ELSE N'DIVERGE' END AS Situacao
FROM (SELECT 1 AS x) u
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = N'GupInformada';
GO

SET NOEXEC OFF;
GO
