SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-122 - OPCIONAL - SÓ COM APROVAÇÃO DO TL.
-- Fora da sequência numerada e fora do pacote GMUD. Não faz parte da ordem do Scripts/HUB/README.md.
-- Retira o perfil Central de Cadastro (3) de quem não está na planilha de 15/11 do time do HUB e recebeu esse perfil pela carga de
-- 13/11 (MUD-116, registro em HUB.CargaUsuarioMUD116). Perfil que não veio da carga de 13/11 não é tocado; o Executivo (2) fica.
-- O que foi retirado fica em HUB.RetiradaPerfilMUD122 para o rollback devolver.
-- Idempotente (a segunda execução não retira nada). Nível de compatibilidade 120.
-- Rollback: OPCIONAL-MUD-122_rollback_retirar_central_fora_planilha_15_11.sql.
-- Depois de rodar, a pessoa precisa sair e entrar no portal. Rodar o 44 (MUD-116) de novo depois deste devolve o perfil (o 44 inclui
-- o que falta): se repetir o 44, rode este de novo em seguida. Em rollback geral, o rollback deste vem antes do rollback do 44.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'[Identity].[User]', N'U') IS NULL OR OBJECT_ID(N'[Identity].[UserSystemProfile]', N'U') IS NULL OR SCHEMA_ID(N'HUB') IS NULL
BEGIN
    RAISERROR(N'Faltam Identity.User, Identity.UserSystemProfile ou o schema HUB. Nada foi alterado.', 16, 1);
    SET NOEXEC ON;
END
GO

DECLARE @Fora TABLE ([Email] NVARCHAR(255) NOT NULL PRIMARY KEY);
INSERT INTO @Fora ([Email]) VALUES (N'rbaldelli@deloitte.com');

BEGIN TRANSACTION;

IF OBJECT_ID(N'[HUB].[RetiradaPerfilMUD122]', N'U') IS NULL
    EXEC (N'CREATE TABLE [HUB].[RetiradaPerfilMUD122] (
        [Id] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_RetiradaPerfilMUD122] PRIMARY KEY,
        [UserId] INT NOT NULL,
        [SystemProfileId] INT NOT NULL,
        [Email] NVARCHAR(255) NOT NULL,
        [CargaMUD116Id] INT NULL,
        [DataRetirada] DATETIME2 NOT NULL CONSTRAINT [DF_RetiradaPerfilMUD122_Data] DEFAULT SYSDATETIME());');

DECLARE @Retirados INT = 0;
IF OBJECT_ID(N'[HUB].[CargaUsuarioMUD116]', N'U') IS NOT NULL
BEGIN
    DECLARE @Alvo TABLE ([UserSystemProfileId] INT PRIMARY KEY, [UserId] INT NOT NULL, [Email] NVARCHAR(255) NOT NULL, [CargaMUD116Id] INT NOT NULL);
    INSERT INTO @Alvo ([UserSystemProfileId], [UserId], [Email], [CargaMUD116Id])
    SELECT p.[Id], p.[UserId], LOWER(LTRIM(RTRIM(u.[Email]))), c.[Id]
    FROM [Identity].[UserSystemProfile] p
    JOIN [Identity].[User] u ON u.[UserID] = p.[UserId]
    JOIN [HUB].[CargaUsuarioMUD116] c ON c.[Tipo] = N'PERFIL' AND c.[UserSystemProfileId] = p.[Id] AND c.[UserId] = p.[UserId]
    WHERE p.[SystemProfileId] = 3 AND LOWER(LTRIM(RTRIM(u.[Email]))) IN (SELECT [Email] FROM @Fora);

    INSERT INTO [HUB].[RetiradaPerfilMUD122] ([UserId], [SystemProfileId], [Email], [CargaMUD116Id])
    SELECT [UserId], 3, [Email], [CargaMUD116Id] FROM @Alvo;
    DELETE p FROM [Identity].[UserSystemProfile] p JOIN @Alvo a ON a.[UserSystemProfileId] = p.[Id];
    SET @Retirados = @@ROWCOUNT;
END
PRINT N'MUD-122 (opcional): perfis Central de Cadastro retirados: ' + CAST(@Retirados AS NVARCHAR(10));

COMMIT TRANSACTION;

-- Conferência: cada e-mail da lista com os perfis que ficaram
SELECT f.[Email],
       CASE WHEN u.[UserID] IS NULL THEN N'não existe' ELSE N'existe' END AS Usuario,
       SUM(CASE WHEN p.[SystemProfileId] = 3 THEN 1 ELSE 0 END) AS Central,
       SUM(CASE WHEN p.[SystemProfileId] = 2 THEN 1 ELSE 0 END) AS Executivo,
       SUM(CASE WHEN p.[SystemProfileId] = 1 THEN 1 ELSE 0 END) AS Administrador
FROM @Fora f
LEFT JOIN [Identity].[User] u ON LOWER(LTRIM(RTRIM(u.[Email]))) = f.[Email]
LEFT JOIN [Identity].[UserSystemProfile] p ON p.[UserId] = u.[UserID]
GROUP BY f.[Email], u.[UserID];
GO

SET NOEXEC OFF;
GO
