SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-128 (rollback): retira a coluna GupInformada. A GUP informada se perde: a primeira grade lista o que se perde
-- (salvar com Save Results As antes de seguir). O GUP do cadastro e o GUP gravado na solicitação não mudam.
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF COL_LENGTH(N'HUB.HUBOpportunities', N'GupInformada') IS NOT NULL
    EXEC (N'SELECT [Id], [GupInformada] AS [GupInformadaQueSePerde] FROM [HUB].[HUBOpportunities] WHERE [GupInformada] IS NOT NULL ORDER BY [Id];');
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'GupInformada') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [GupInformada];
COMMIT TRANSACTION;
GO

-- A função de acesso usa SELECT O.*: sem recompilar, consultá-la depois do DROP dá erro
IF OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess') IS NOT NULL
    EXEC sys.sp_refreshsqlmodule N'HUB.fn_GetOpportunitiesByUserAccess';
GO

SET NOEXEC OFF;
GO
