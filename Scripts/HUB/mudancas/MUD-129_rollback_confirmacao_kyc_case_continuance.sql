SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-129 (rollback): retira as colunas ConfirmacaoEnvolvidosBck, CaseContinuanceDrms e NumeroDrmsAnterior. As respostas se
-- perdem: as grades listam o que se perde (salvar com Save Results As antes de seguir).
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF COL_LENGTH(N'HUB.HUBOpportunities', N'ConfirmacaoEnvolvidosBck') IS NOT NULL
    EXEC (N'SELECT [Id], [ConfirmacaoEnvolvidosBck] AS [ConfirmacaoQueSePerde] FROM [HUB].[HUBOpportunities] WHERE [ConfirmacaoEnvolvidosBck] IS NOT NULL ORDER BY [Id];');
GO
IF COL_LENGTH(N'HUB.HUBOpportunities', N'CaseContinuanceDrms') IS NOT NULL AND COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroDrmsAnterior') IS NOT NULL
    EXEC (N'SELECT [Id], [CaseContinuanceDrms] AS [CaseContinuanceQueSePerde], [NumeroDrmsAnterior] AS [NumeroDrmsAnteriorQueSePerde] FROM [HUB].[HUBOpportunities] WHERE [CaseContinuanceDrms] IS NOT NULL OR [NumeroDrmsAnterior] IS NOT NULL ORDER BY [Id];');
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroDrmsAnterior') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [NumeroDrmsAnterior];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'CaseContinuanceDrms') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [CaseContinuanceDrms];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ConfirmacaoEnvolvidosBck') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [ConfirmacaoEnvolvidosBck];
COMMIT TRANSACTION;
GO

-- A função de acesso usa SELECT O.*: sem recompilar, consultá-la depois do DROP dá erro
IF OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess') IS NOT NULL
    EXEC sys.sp_refreshsqlmodule N'HUB.fn_GetOpportunitiesByUserAccess';
GO

SET NOEXEC OFF;
GO
