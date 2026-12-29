SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Rollback do 02 (DDL-funcao_acesso_HUB): remove a função de acesso (só se o formulário for retirado).
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess') IS NOT NULL DROP FUNCTION HUB.fn_GetOpportunitiesByUserAccess;
GO

SET NOEXEC OFF;
GO
