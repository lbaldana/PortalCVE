SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-118: carga de usuários pedida em 15/11 (Central de Cadastro do time do HUB, Administrador e Executivo)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-118_carga_usuarios_15_11.sql
-- Lista da área: 23 profissionais do HUB com Central de Cadastro e Executivo (como na carga de 13/11); 2 deles também com
-- Administrador; 1 pessoa só com Executivo.
-- Só inclui: usuário que não existe (pelo e-mail) e perfil que o usuário ainda não tem. Nunca altera nem apaga usuário,
-- perfil ou vínculo existente. O que foi incluído fica em HUB.CargaUsuarioMUD118 para o rollback retirar só isso.
-- Perfis: 1 Administrador, 2 Executivo, 3 Central de Cadastro. Quem tem mais de um escolhe o perfil no login.
-- Pré-requisitos: Scripts/HUB/01 (schema HUB), tabelas Identity.User, Identity.UserSystemProfile e Identity.SystemProfile.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-118_rollback_carga_usuarios_15_11.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'[Identity].[User]', N'U') IS NULL OR OBJECT_ID(N'[Identity].[UserSystemProfile]', N'U') IS NULL OR SCHEMA_ID(N'HUB') IS NULL
BEGIN
    RAISERROR(N'Faltam Identity.User, Identity.UserSystemProfile ou o schema HUB. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

IF OBJECT_ID(N'[Identity].[SystemProfile]', N'U') IS NOT NULL
   AND (SELECT COUNT(*) FROM [Identity].[SystemProfile] WHERE [Id] IN (1, 2, 3)) <> 3
BEGIN
    RAISERROR(N'Perfis 1 (Administrador), 2 (Executivo) e 3 (Central de Cadastro) não encontrados em Identity.SystemProfile. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

IF OBJECT_ID(N'[HUB].[CargaUsuarioMUD118]', N'U') IS NULL
    CREATE TABLE [HUB].[CargaUsuarioMUD118] (
        [Id] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_CargaUsuarioMUD118] PRIMARY KEY,
        [Tipo] NVARCHAR(10) NOT NULL,          -- USUARIO ou PERFIL
        [UserId] INT NOT NULL,
        [UserSystemProfileId] INT NULL,
        [DataCarga] DATETIME2 NOT NULL CONSTRAINT [DF_CargaUsuarioMUD118_Data] DEFAULT SYSDATETIME());
GO

BEGIN TRANSACTION;

DECLARE @Lista TABLE ([Email] NVARCHAR(255) NOT NULL, [Nome] NVARCHAR(200) NOT NULL, [Perfil] INT NOT NULL);

-- Central de Cadastro e Executivo (planilha do time do HUB)
INSERT INTO @Lista ([Email], [Nome], [Perfil])
SELECT p.[Email], p.[Nome], f.[Perfil]
FROM (VALUES
    (N'adrisilva@deloitte.com', N'Adriana Goncalves da Silva'),
    (N'anmorais@deloitte.com', N'Ana Alessandra da Fonseca Morais'),
    (N'crisferreira@deloitte.com', N'Cristiano Trindade Ferreira'),
    (N'dayvgoncalves@deloitte.com', N'Dayvid Alan da Silva Goncalves'),
    (N'jamysilva@deloitte.com', N'Jamysom de Alencar Silva'),
    (N'jaquesantos@deloitte.com', N'Jaqueline Rodrigues dos Santos'),
    (N'jessicamelo@deloitte.com', N'Jessica da Silva Melo'),
    (N'joaraujo@deloitte.com', N'Joao Vitor Roque Araujo'),
    (N'kmauricio@deloitte.com', N'Karen Priscila Mauricio'),
    (N'lucasfurlan@deloitte.com', N'Lucas da Silva Furlan'),
    (N'lucaspferreira@deloitte.com', N'Lucas Pinho Ferreira'),
    (N'luizrsilva@deloitte.com', N'Luiz Ribeiro da Silva Junior'),
    (N'mariasaraujo@deloitte.com', N'Maria Sabrina de Almeida Freire Araujo'),
    (N'marmesquita@deloitte.com', N'Maria Vitoria de Carvalho Mesquita'),
    (N'mtamane@deloitte.com', N'Marisa Y Fen Chen Tamane'),
    (N'pasilva@deloitte.com', N'Patricia Costa Silva'),
    (N'piesantos@deloitte.com', N'Pietra Louise Oliveira Santos'),
    (N'rafaecarvalho@deloitte.com', N'Rafaella Maria Sa de Oliveira Carvalho'),
    (N'refreire@deloitte.com', N'Renan Barbosa Jeronimo Freire'),
    (N'thidani@deloitte.com', N'Tatiana Yuri Koga Hidani'),
    (N'thprado@deloitte.com', N'Thais Cristina Goncalves do Prado'),
    (N'thiasouza@deloitte.com', N'Thiago Miguel de Souza'),
    (N'victmelo@deloitte.com', N'Victor Formigoni de Melo')) p ([Email], [Nome])
CROSS JOIN (VALUES (2), (3)) f ([Perfil]);

-- Administrador
INSERT INTO @Lista ([Email], [Nome], [Perfil]) VALUES
    (N'adrisilva@deloitte.com', N'Adriana Goncalves da Silva', 1),
    (N'thidani@deloitte.com', N'Tatiana Yuri Koga Hidani', 1);

-- Só Executivo
INSERT INTO @Lista ([Email], [Nome], [Perfil]) VALUES
    (N'lrezende@deloitte.com', N'Rezende', 2);

-- Usuários: só os e-mails que ainda não existem (comparação sem diferenciar maiúsculas e espaços)
DECLARE @Novos TABLE ([UserID] INT);
INSERT INTO [Identity].[User] ([Email], [Name], [IsActive])
OUTPUT inserted.[UserID] INTO @Novos ([UserID])
SELECT n.[Email], n.[Nome], 1
FROM (SELECT [Email], MIN([Nome]) AS [Nome] FROM @Lista GROUP BY [Email]) n
WHERE NOT EXISTS (SELECT 1 FROM [Identity].[User] u WHERE LOWER(LTRIM(RTRIM(u.[Email]))) = n.[Email]);
INSERT INTO [HUB].[CargaUsuarioMUD118] ([Tipo], [UserId]) SELECT N'USUARIO', [UserID] FROM @Novos;
PRINT N'MUD-118: usuários incluídos: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- Perfis: só o vínculo que o usuário ainda não tem (usuário repetido pelo e-mail: o de menor UserID)
DECLARE @NovosPerfis TABLE ([Id] INT, [UserId] INT);
INSERT INTO [Identity].[UserSystemProfile] ([UserId], [SystemProfileId])
OUTPUT inserted.[Id], inserted.[UserId] INTO @NovosPerfis ([Id], [UserId])
SELECT u.[UserID], l.[Perfil]
FROM @Lista l
CROSS APPLY (SELECT MIN(x.[UserID]) AS [UserID] FROM [Identity].[User] x WHERE LOWER(LTRIM(RTRIM(x.[Email]))) = l.[Email]) u
WHERE u.[UserID] IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM [Identity].[UserSystemProfile] p WHERE p.[UserId] = u.[UserID] AND p.[SystemProfileId] = l.[Perfil]);
INSERT INTO [HUB].[CargaUsuarioMUD118] ([Tipo], [UserId], [UserSystemProfileId]) SELECT N'PERFIL', [UserId], [Id] FROM @NovosPerfis;
PRINT N'MUD-118: perfis incluídos: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: 1 linha. Esperado: Usuarios 24, Inativos 0, Executivo 24, Central 23 e Administrador 2 (independe do que já existia antes).
-- Inativos > 0: usuário que já existia desativado (o script não altera usuário existente); informar o TL.
SELECT COUNT(DISTINCT u.[UserID]) AS Usuarios,
       COUNT(DISTINCT CASE WHEN u.[IsActive] = 0 THEN u.[UserID] END) AS Inativos,
       COUNT(DISTINCT CASE WHEN p.[SystemProfileId] = 2 THEN u.[UserID] END) AS Executivo,
       COUNT(DISTINCT CASE WHEN p.[SystemProfileId] = 3 THEN u.[UserID] END) AS Central,
       COUNT(DISTINCT CASE WHEN p.[SystemProfileId] = 1 AND LOWER(LTRIM(RTRIM(u.[Email]))) IN (N'adrisilva@deloitte.com', N'thidani@deloitte.com') THEN u.[UserID] END) AS Administrador
FROM [Identity].[User] u
JOIN [Identity].[UserSystemProfile] p ON p.[UserId] = u.[UserID] AND p.[SystemProfileId] IN (1, 2, 3)
WHERE LOWER(LTRIM(RTRIM(u.[Email]))) IN (N'adrisilva@deloitte.com', N'anmorais@deloitte.com', N'crisferreira@deloitte.com', N'dayvgoncalves@deloitte.com',
    N'jamysilva@deloitte.com', N'jaquesantos@deloitte.com', N'jessicamelo@deloitte.com', N'joaraujo@deloitte.com', N'kmauricio@deloitte.com',
    N'lucasfurlan@deloitte.com', N'lucaspferreira@deloitte.com', N'luizrsilva@deloitte.com', N'mariasaraujo@deloitte.com', N'marmesquita@deloitte.com',
    N'mtamane@deloitte.com', N'pasilva@deloitte.com', N'piesantos@deloitte.com', N'rafaecarvalho@deloitte.com', N'refreire@deloitte.com',
    N'thidani@deloitte.com', N'thprado@deloitte.com', N'thiasouza@deloitte.com', N'victmelo@deloitte.com', N'lrezende@deloitte.com');
SELECT [Tipo], COUNT(*) AS IncluidosPelaCarga FROM [HUB].[CargaUsuarioMUD118] GROUP BY [Tipo];
GO

SET NOEXEC OFF;
GO
