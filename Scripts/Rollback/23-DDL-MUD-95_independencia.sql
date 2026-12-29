SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Rollback do 23 (DDL-MUD-95_independencia): retira as 4 colunas da Independência e os 4 tipos de anexo sem anexo gravado.
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'CondicoesIndependencia') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [CondicoesIndependencia];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ClienteConstaDesc') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [ClienteConstaDesc];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'NomeLcsp') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [NomeLcsp];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'LinkSrm') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [LinkSrm];
DELETE c FROM [HUB].[HUBOpportunityAnexoCategoria] c
WHERE c.Codigo IN (N'IND_DESC_PESQUISA', N'IND_SRM_APROVADO', N'IND_DCCS_RESULTADO', N'IND_DCCS_ACOES')
  AND NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityAnexo] a WHERE a.CategoriaId = c.Id);
SELECT c.Codigo, N'mantido: há anexo gravado' AS Situacao FROM [HUB].[HUBOpportunityAnexoCategoria] c WHERE c.Codigo IN (N'IND_DESC_PESQUISA', N'IND_SRM_APROVADO', N'IND_DCCS_RESULTADO', N'IND_DCCS_ACOES');
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
