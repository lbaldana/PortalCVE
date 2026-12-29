SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-106 (rollback): desfaz só o que a MUD-106 criou.
-- Só com a API e o portal da versão anterior. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HUBOpportunities_AnalistaAtendimentoEmail' AND object_id = OBJECT_ID(N'HUB.HUBOpportunities'))
    DROP INDEX [IX_HUBOpportunities_AnalistaAtendimentoEmail] ON [HUB].[HUBOpportunities];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'AnalistaAtendimentoNome') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [AnalistaAtendimentoNome];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'AnalistaAtendimentoEmail') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [AnalistaAtendimentoEmail];
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
