SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-110 (rollback): desfaz só o que a MUD-110 criou.
-- Só com a API e o portal da versão anterior. Apaga as respostas de Abertura de novo engagement e o Número do engagement de origem.
-- Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'AberturaNovoEngagement';
IF COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroEngagementOrigem') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [NumeroEngagementOrigem];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'AberturaNovoEngagement') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [AberturaNovoEngagement];
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
