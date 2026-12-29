SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-118 (rollback): retira só os perfis e usuários incluídos pela MUD-118 (registrados em HUB.CargaUsuarioMUD118)
-- e apaga essa tabela de registro. Usuário incluído pela carga que já tem outro vínculo (perfil, aceite de política, alerta ou qualquer
-- tabela com chave estrangeira para Identity.User) não é apagado e continua no registro; nesse caso o registro não é apagado.
-- Usuários e perfis que já existiam antes da carga não mudam. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'[HUB].[CargaUsuarioMUD118]', N'U') IS NULL
BEGIN
    PRINT N'MUD-118 (rollback): nada a desfazer.';
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

DELETE p FROM [Identity].[UserSystemProfile] p
JOIN [HUB].[CargaUsuarioMUD118] c ON c.[Tipo] = N'PERFIL' AND c.[UserSystemProfileId] = p.[Id] AND c.[UserId] = p.[UserId];
PRINT N'MUD-118 (rollback): perfis retirados: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));
DELETE c FROM [HUB].[CargaUsuarioMUD118] c WHERE c.[Tipo] = N'PERFIL'
    AND NOT EXISTS (SELECT 1 FROM [Identity].[UserSystemProfile] p WHERE p.[Id] = c.[UserSystemProfileId]);

-- Usuário só sai sem nenhuma linha nas tabelas que apontam para Identity.User (lidas de sys.foreign_keys)
DECLARE @Filtro NVARCHAR(MAX) = N'';
SELECT @Filtro = @Filtro + N' AND NOT EXISTS (SELECT 1 FROM ' + QUOTENAME(SCHEMA_NAME(t.[schema_id])) + N'.' + QUOTENAME(t.[name])
    + N' x WHERE x.' + QUOTENAME(c.[name]) + N' = u.[UserID])'
FROM sys.foreign_key_columns f
JOIN sys.tables t ON t.[object_id] = f.[parent_object_id]
JOIN sys.columns c ON c.[object_id] = f.[parent_object_id] AND c.[column_id] = f.[parent_column_id]
WHERE f.[referenced_object_id] = OBJECT_ID(N'[Identity].[User]');
DECLARE @Sql NVARCHAR(MAX) = N'DECLARE @Apagados TABLE ([UserID] INT);
DELETE u OUTPUT deleted.[UserID] INTO @Apagados FROM [Identity].[User] u
JOIN [HUB].[CargaUsuarioMUD118] c ON c.[Tipo] = N''USUARIO'' AND c.[UserId] = u.[UserID]
WHERE NOT EXISTS (SELECT 1 FROM [Identity].[UserSystemProfile] p WHERE p.[UserId] = u.[UserID])' + @Filtro + N';
PRINT N''MUD-118 (rollback): usuários retirados: '' + CAST(@@ROWCOUNT AS NVARCHAR(10));
DELETE c FROM [HUB].[CargaUsuarioMUD118] c JOIN @Apagados a ON a.[UserID] = c.[UserId] AND c.[Tipo] = N''USUARIO'';';
EXEC (@Sql);

IF EXISTS (SELECT 1 FROM [HUB].[CargaUsuarioMUD118])
    SELECT N'ficou (tem outro vínculo)' AS Situacao, c.[Tipo], u.[Email] FROM [HUB].[CargaUsuarioMUD118] c LEFT JOIN [Identity].[User] u ON u.[UserID] = c.[UserId];
ELSE
    DROP TABLE [HUB].[CargaUsuarioMUD118];

COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
