SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-124 (rollback): desfaz só o que a MUD-124 criou (as 13 colunas de Pricing e Orals).
-- Só com a API e o portal da versão anterior. Apaga as respostas de Pricing e Orals. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ6') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [OralsQ6];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ5') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [OralsQ5];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ4') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [OralsQ4];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ3') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [OralsQ3];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ2') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [OralsQ2];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ1') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [OralsQ1];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ7') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [PricingQ7];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ6') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [PricingQ6];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ5') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [PricingQ5];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ4') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [PricingQ4];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ3') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [PricingQ3];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ2') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [PricingQ2];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ1') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [PricingQ1];
COMMIT TRANSACTION;
GO

-- A função de acesso (SELECT O.* em HUB.fn_GetOpportunitiesByUserAccess) guarda a lista de colunas da última compilação (o 52 a recompila
-- com estas colunas): sem recompilar, consultar a função depois de retirar a coluna dá o erro 4502.
IF OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess') IS NOT NULL
    EXEC sys.sp_refreshsqlmodule N'HUB.fn_GetOpportunitiesByUserAccess';
GO

SET NOEXEC OFF;
GO
