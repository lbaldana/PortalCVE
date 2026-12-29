SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-121 (rollback): desfaz só o que a MUD-121 criou.
-- Só com a API e o portal da versão anterior. Apaga o que foi digitado nas 4 colunas. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PrimaryReferralSourceContact') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [PrimaryReferralSourceContact];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PrimaryReferralSource') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [PrimaryReferralSource];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ReferralSourceCategory') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [ReferralSourceCategory];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'AlliancePartner') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [AlliancePartner];
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
