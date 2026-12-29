SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-107 (rollback): retira as permissões da lista de analistas e da exportação e seus vínculos.
-- Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'Identity.Permission', N'U') IS NOT NULL AND OBJECT_ID(N'Identity.SystemProfilePermission', N'U') IS NOT NULL
BEGIN
    BEGIN TRANSACTION;
    DELETE sp FROM [Identity].[SystemProfilePermission] sp
    JOIN [Identity].[Permission] p ON p.Id = sp.PermissionId
    WHERE p.[Type] = N'frontend' AND p.[Url] IN (N'/FormularioSolicitacao/Analistas', N'/FormularioSolicitacao/Exportar');
    DELETE FROM [Identity].[Permission]
    WHERE [Type] = N'frontend' AND [Url] IN (N'/FormularioSolicitacao/Analistas', N'/FormularioSolicitacao/Exportar');
    COMMIT TRANSACTION;
END
GO

SET NOEXEC OFF;
GO
