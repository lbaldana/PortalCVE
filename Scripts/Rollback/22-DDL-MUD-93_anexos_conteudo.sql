SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Rollback do 22 (DDL-MUD-93_anexos_conteudo): apaga a tabela do conteúdo dos anexos (os arquivos enviados se perdem; só se o formulário for retirado).
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunityAnexoConteudo', N'U') IS NOT NULL DROP TABLE HUB.HUBOpportunityAnexoConteudo;
GO

SET NOEXEC OFF;
GO
