SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-114 (rollback): desfaz só o que a MUD-114 criou.
-- Só com a API e o portal da versão anterior. Apaga o que foi digitado nas 8 colunas. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ComentarioValidacaoDrms') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [ComentarioValidacaoDrms];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'LinkDccs') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [LinkDccs];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'AcaoASerTomada') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [AcaoASerTomada];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'IdSrm') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [IdSrm];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'DescricaoOportunidadePt') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [DescricaoOportunidadePt];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusTextoOrcamento') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [StatusTextoOrcamento];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusTextoRisco') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [StatusTextoRisco];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusTextoIndependencia') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [StatusTextoIndependencia];
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
