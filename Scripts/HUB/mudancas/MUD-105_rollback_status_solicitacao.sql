SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-105 (rollback): desfaz só o que a MUD-105 criou.
-- Só com a API e o portal da versão anterior. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusAtendimento') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [StatusAtendimento];
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'StatusAtendimento';
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
