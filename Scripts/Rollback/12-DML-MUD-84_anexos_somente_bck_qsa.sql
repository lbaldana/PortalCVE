SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Rollback do 12 (DML-MUD-84_anexos_somente_bck_qsa): reativa os 3 tipos de anexo do KYC-BCK e devolve nome e ordem de BCK e QSA.
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
UPDATE HUB.HUBOpportunityAnexoCategoria SET Ativa = 1 WHERE Codigo IN (N'BCK_SRM_APROVADO', N'BCK_RESULTADO_DCCS', N'BCK_ACOES_DCCS');
UPDATE HUB.HUBOpportunityAnexoCategoria SET Nome = N'BCKs', Ordem = 40 WHERE Codigo = N'BCK_BCKS';
UPDATE HUB.HUBOpportunityAnexoCategoria SET Nome = N'QSA empresas', Ordem = 50 WHERE Codigo = N'BCK_QSA_EMPRESAS';
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
