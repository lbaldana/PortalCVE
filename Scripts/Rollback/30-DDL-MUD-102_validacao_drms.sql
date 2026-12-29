SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-102 (rollback): retira a coluna ValidacaoDrmsHub e a lista.
-- Só com a API e o portal da versão anterior. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ValidacaoDrmsHub') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [ValidacaoDrmsHub];
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub';
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
