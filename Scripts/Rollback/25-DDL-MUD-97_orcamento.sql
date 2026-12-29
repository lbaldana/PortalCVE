SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Rollback do 25 (DDL-MUD-97_orcamento): retira as 3 colunas do Orçamento e os 2 tipos de anexo sem anexo gravado.
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroEngagementCriado') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [NumeroEngagementCriado];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ReembolsoDespesas') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [ReembolsoDespesas];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ReservadoTextoOrcamento') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [ReservadoTextoOrcamento];
DELETE c FROM [HUB].[HUBOpportunityAnexoCategoria] c
WHERE c.Codigo IN (N'ORC_PROPOSTA_FINAL', N'ORC_ACEITE_CLIENTE')
  AND NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityAnexo] a WHERE a.CategoriaId = c.Id);
SELECT c.Codigo, N'mantido: há anexo gravado' AS Situacao FROM [HUB].[HUBOpportunityAnexoCategoria] c WHERE c.Codigo IN (N'ORC_PROPOSTA_FINAL', N'ORC_ACEITE_CLIENTE');
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
