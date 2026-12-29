SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Rollback do 09 (DML-MUD-73_permissao_consulta_cliente): tira dos perfis a URL da consulta de cliente.
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
DELETE spp FROM [Identity].[SystemProfilePermission] spp JOIN [Identity].[Permission] p ON p.Id = spp.PermissionId WHERE p.Url = N'/FormularioSolicitacaoCliente/Consultar';
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
