SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-121: campos do Júpiter em Basic Information conforme a Source of Opportunity (15/11)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-121_campos_source_opportunity.sql
-- Alliance Partner (Source of Opportunity = Alliance Partner Sourced) e Referral Source Category, Primary Referral Source e
-- Primary Referral Source Contact (Source of Opportunity = Referral - External). Colunas NVARCHAR(255) NULL; a Referral Source Category
-- usa a lista gCRM_Referral_Source_Category__c (carregada pelo 04) e os outros três são texto livre.
-- Pré-requisitos: Scripts/HUB/01.
-- Idempotente. Nível de compatibilidade 120. Não altera dados. Rollback: MUD-121_rollback_campos_source_opportunity.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities. Rode antes o Scripts/HUB/01. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'AlliancePartner') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [AlliancePartner] NVARCHAR(255) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ReferralSourceCategory') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ReferralSourceCategory] NVARCHAR(255) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PrimaryReferralSource') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [PrimaryReferralSource] NVARCHAR(255) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PrimaryReferralSourceContact') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [PrimaryReferralSourceContact] NVARCHAR(255) NULL;

COMMIT TRANSACTION;
GO

-- Conferência: 4 linhas ok.
SELECT N'AlliancePartner' AS Item, CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'AlliancePartner') IS NULL THEN N'FALTA' ELSE N'ok' END AS Situacao
UNION ALL SELECT N'ReferralSourceCategory', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'ReferralSourceCategory') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'PrimaryReferralSource', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'PrimaryReferralSource') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'PrimaryReferralSourceContact', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'PrimaryReferralSourceContact') IS NULL THEN N'FALTA' ELSE N'ok' END;
GO

SET NOEXEC OFF;
GO
