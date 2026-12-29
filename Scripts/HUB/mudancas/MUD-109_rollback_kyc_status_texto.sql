SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-109 (rollback): desfaz só o que a MUD-109 criou.
-- Só com a API e o portal da versão anterior. Apaga o Status texto do KYC-BCK já preenchido. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusTextoBck') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [StatusTextoBck];
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
