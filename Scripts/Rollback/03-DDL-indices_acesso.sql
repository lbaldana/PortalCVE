SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Rollback do 03 (DDL-indices_acesso): remove os 3 índices criados pelo 03 (só os de mesmo nome).
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'Opportunity.OpportunitySecurityAccess') AND name = N'IX_OpportunitySecurityAccess_UserEmail_Projeto') DROP INDEX [IX_OpportunitySecurityAccess_UserEmail_Projeto] ON Opportunity.OpportunitySecurityAccess;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'Opportunity.OpportunitySecurityAccess') AND name = N'IX_OpportunitySecurityAccess_Projeto_UserEmail') DROP INDEX [IX_OpportunitySecurityAccess_Projeto_UserEmail] ON Opportunity.OpportunitySecurityAccess;
IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'Opportunity.OpportunitySecurityAccess') AND name = N'IX_OpportunitySecurityAccess_UserName') DROP INDEX [IX_OpportunitySecurityAccess_UserName] ON Opportunity.OpportunitySecurityAccess;
GO

SET NOEXEC OFF;
GO
