SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-122 (rollback) - OPCIONAL: devolve os perfis retirados pela MUD-122 (registro em HUB.RetiradaPerfilMUD122) e apaga
-- esse registro. Se o registro da carga de 13/11 (HUB.CargaUsuarioMUD116) ainda existir, ele volta a apontar para o perfil devolvido,
-- para o rollback do 44 continuar retirando só o que a carga incluiu. Idempotente. Nível de compatibilidade 120.
-- Depois de rodar, a pessoa precisa sair e entrar no portal.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'[HUB].[RetiradaPerfilMUD122]', N'U') IS NULL
BEGIN
    PRINT N'MUD-122 (rollback): nada a desfazer.';
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

DECLARE @Devolvidos INT = 0, @Id INT, @UserId INT, @Perfil INT, @Carga INT, @Novo INT;
DECLARE c CURSOR LOCAL FAST_FORWARD FOR
    SELECT [Id], [UserId], [SystemProfileId], [CargaMUD116Id] FROM [HUB].[RetiradaPerfilMUD122] ORDER BY [Id];
OPEN c;
FETCH NEXT FROM c INTO @Id, @UserId, @Perfil, @Carga;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @Novo = (SELECT TOP (1) [Id] FROM [Identity].[UserSystemProfile] WHERE [UserId] = @UserId AND [SystemProfileId] = @Perfil);
    IF @Novo IS NULL
    BEGIN
        INSERT INTO [Identity].[UserSystemProfile] ([UserId], [SystemProfileId]) VALUES (@UserId, @Perfil);
        SET @Novo = SCOPE_IDENTITY();
        SET @Devolvidos = @Devolvidos + 1;
    END
    IF @Carga IS NOT NULL AND OBJECT_ID(N'[HUB].[CargaUsuarioMUD116]', N'U') IS NOT NULL
        EXEC sp_executesql N'UPDATE [HUB].[CargaUsuarioMUD116] SET [UserSystemProfileId] = @Novo WHERE [Id] = @Carga AND [Tipo] = N''PERFIL'';',
            N'@Novo INT, @Carga INT', @Novo, @Carga;
    DELETE FROM [HUB].[RetiradaPerfilMUD122] WHERE [Id] = @Id;
    FETCH NEXT FROM c INTO @Id, @UserId, @Perfil, @Carga;
END
CLOSE c;
DEALLOCATE c;
PRINT N'MUD-122 (rollback): perfis devolvidos: ' + CAST(@Devolvidos AS NVARCHAR(10));

IF NOT EXISTS (SELECT 1 FROM [HUB].[RetiradaPerfilMUD122])
    DROP TABLE [HUB].[RetiradaPerfilMUD122];

COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
