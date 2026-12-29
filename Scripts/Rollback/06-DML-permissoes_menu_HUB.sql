SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Rollback do 06 (DML-permissoes_menu_HUB): tira o menu do formulário dos perfis (as URLs ficam).
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
DELETE spp FROM [Identity].[SystemProfilePermission] spp JOIN [Identity].[Permission] p ON p.Id = spp.PermissionId WHERE p.[Type] = N'menu' AND p.Url = N'/FormularioSolicitacao';
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
