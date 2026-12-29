SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Rollback do 24 (DDL-MUD-96_riscos): retira a coluna do Analista DRMS e os 5 tipos de anexo de Riscos sem anexo gravado.
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'AnalistaDrms') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [AnalistaDrms];
DELETE c FROM [HUB].[HUBOpportunityAnexoCategoria] c
WHERE c.Codigo IN (N'RSC_PMR', N'RSC_PROPOSTA_DRAFT', N'RSC_PAF_DRAFT', N'RSC_MEMORANDO', N'RSC_DRMS_APROVADO')
  AND NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityAnexo] a WHERE a.CategoriaId = c.Id);
SELECT c.Codigo, N'mantido: há anexo gravado' AS Situacao FROM [HUB].[HUBOpportunityAnexoCategoria] c WHERE c.Codigo IN (N'RSC_PMR', N'RSC_PROPOSTA_DRAFT', N'RSC_PAF_DRAFT', N'RSC_MEMORANDO', N'RSC_DRMS_APROVADO');
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
