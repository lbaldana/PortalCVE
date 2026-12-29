SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Sustentação 13: perfis, menu e páginas de Administração de um usuário (SOMENTE LEITURA)
   Uso: informar @Email e rodar tudo (F5). Não grava nada no banco. Nível de compatibilidade 120.
   Resultados:
     1. O usuário (existe, ativo, quantos perfis) e se foi incluído pelas cargas de usuários do HUB (scripts 44 e 46).
     2. Os perfis da conta e a origem de cada vínculo (carga 44, carga 46 ou sem registro das cargas).
     3. Itens de menu de cada perfil, como a barra os monta: topo, submenu, submenu sem o pai (não aparece) ou oculto;
        Destaque = ADMINISTRAÇÃO no item de topo Administração e nos submenus dele.
     4. Páginas de Administração liberadas (permissão frontend) em cada perfil: o que abre digitando a URL.
     5. Perfis do ambiente ligados ao menu ou às páginas de Administração (independe do e-mail).
     6. Resumo para a árvore de decisão do teste.
   A barra mostra só o menu do perfil escolhido no login (o selo ao lado do nome). As permissões ficam na sessão:
   depois de qualquer correção, o usuário sai e entra de novo.
   ===================================================================================== */
SET NOCOUNT ON;
DECLARE @Email NVARCHAR(255) = N'informe.o.email@empresa.com';   -- <<< e-mail do usuário
SET @Email = LOWER(LTRIM(RTRIM(@Email)));

/* Registros das cargas de usuários do HUB, quando as tabelas existem no ambiente */
IF OBJECT_ID(N'tempdb..#Origem') IS NOT NULL DROP TABLE #Origem;
CREATE TABLE #Origem (Tipo NVARCHAR(10) NOT NULL, UserId INT NOT NULL, UserSystemProfileId INT NULL, Carga NVARCHAR(60) NOT NULL, DataCarga DATETIME2 NULL);
IF OBJECT_ID(N'[HUB].[CargaUsuarioMUD116]', N'U') IS NOT NULL
    EXEC (N'INSERT INTO #Origem SELECT [Tipo], [UserId], [UserSystemProfileId], N''carga MUD-116 (script 44)'', [DataCarga] FROM [HUB].[CargaUsuarioMUD116];');
IF OBJECT_ID(N'[HUB].[CargaUsuarioMUD118]', N'U') IS NOT NULL
    EXEC (N'INSERT INTO #Origem SELECT [Tipo], [UserId], [UserSystemProfileId], N''carga MUD-118 (script 46)'', [DataCarga] FROM [HUB].[CargaUsuarioMUD118];');

/* Itens de menu do ambiente, com a chave numérica que a barra usa (inteira = topo; decimal = submenu do inteiro) */
IF OBJECT_ID(N'tempdb..#Menu') IS NOT NULL DROP TABLE #Menu;
SELECT p.[Id], p.[Key] AS Chave, TRY_CAST(p.[Key] AS DECIMAL(9, 2)) AS ChaveNum, p.[Url], CAST(p.[Description] AS NVARCHAR(400)) AS Texto
INTO #Menu
FROM [Identity].[Permission] p
WHERE LOWER(p.[Type]) = N'menu';

/* Item de topo Administração e os submenus dele */
DECLARE @Admin TABLE ([Id] INT PRIMARY KEY, Topo BIT NOT NULL);
INSERT INTO @Admin ([Id], Topo)
SELECT m.[Id], CASE WHEN m.ChaveNum = pai.ChaveNum THEN 1 ELSE 0 END
FROM #Menu m
JOIN #Menu pai ON pai.ChaveNum IS NOT NULL AND pai.ChaveNum % 1 = 0 AND pai.Texto LIKE N'%Administra%'
WHERE m.ChaveNum IS NOT NULL AND FLOOR(m.ChaveNum) = pai.ChaveNum
GROUP BY m.[Id], m.ChaveNum, pai.ChaveNum;

/* Páginas de Administração: as URLs dos submenus de Administração e os módulos de cadastro de acesso do portal */
DECLARE @PaginasAdmin TABLE ([Url] NVARCHAR(1000) NOT NULL);
INSERT INTO @PaginasAdmin ([Url])
SELECT DISTINCT LOWER(m.[Url]) FROM #Menu m JOIN @Admin a ON a.[Id] = m.[Id] WHERE m.[Url] NOT IN (N'', N'#');
INSERT INTO @PaginasAdmin ([Url]) VALUES (N'/user'), (N'/permission'), (N'/systemprofile'), (N'/systemprofilepermission'), (N'/usersystemprofile'), (N'/privacypolicy');

/* 1. Usuário */
IF NOT EXISTS (SELECT 1 FROM [Identity].[User] WHERE LOWER(LTRIM(RTRIM([Email]))) = @Email)
    SELECT @Email AS Email, N'Usuário não cadastrado no portal (Identity.User)' AS Situacao;
ELSE
    SELECT u.[UserID], u.[Email], u.[Name] AS Nome, u.[IsActive] AS Ativo,
           (SELECT COUNT(*) FROM [Identity].[UserSystemProfile] usp WHERE usp.[UserId] = u.[UserID]) AS QtdPerfis,
           ISNULL((SELECT TOP 1 o.Carga + N' em ' + CONVERT(NVARCHAR(16), o.DataCarga, 120) FROM #Origem o
                   WHERE o.Tipo = N'USUARIO' AND o.UserId = u.[UserID] ORDER BY o.DataCarga),
                  N'sem registro das cargas do HUB (já existia ou foi incluído por outro caminho)') AS OrigemDoUsuario
    FROM [Identity].[User] u
    WHERE LOWER(LTRIM(RTRIM(u.[Email]))) = @Email
    ORDER BY u.[UserID];

/* 2. Perfis da conta e origem de cada vínculo */
SELECT u.[UserID], usp.[Id] AS UserSystemProfileId, usp.[SystemProfileId], s.[Name] AS Perfil,
       CASE WHEN usp.[SystemProfileId] = 1 OR s.[Name] LIKE N'Administrador%' THEN N'ADMINISTRADOR' ELSE N'' END AS Destaque,
       ISNULL((SELECT TOP 1 o.Carga + N' em ' + CONVERT(NVARCHAR(16), o.DataCarga, 120) FROM #Origem o
               WHERE o.Tipo = N'PERFIL' AND o.UserSystemProfileId = usp.[Id] ORDER BY o.DataCarga),
              N'sem registro das cargas do HUB (vínculo anterior ou feito pela tela de perfis do portal)') AS OrigemDoVinculo
FROM [Identity].[User] u
JOIN [Identity].[UserSystemProfile] usp ON usp.[UserId] = u.[UserID]
LEFT JOIN [Identity].[SystemProfile] s ON s.[Id] = usp.[SystemProfileId]
WHERE LOWER(LTRIM(RTRIM(u.[Email]))) = @Email
ORDER BY u.[UserID], usp.[SystemProfileId];

/* 3. Itens de menu de cada perfil da conta */
SELECT usp.[SystemProfileId], s.[Name] AS Perfil, m.[Id] AS PermissionId, m.Chave, m.[Url], m.Texto,
       CASE WHEN m.ChaveNum IS NULL THEN N'não aparece (chave não numérica)'
            WHEN m.ChaveNum % 1 = 0 AND usp.[SystemProfileId] <> 1 AND (m.Texto LIKE N'Relat_rios' OR LOWER(m.[Url]) = N'/report' OR LOWER(m.[Url]) LIKE N'/report/%')
                THEN N'oculto (Relatórios só para o Administrador)'
            WHEN m.ChaveNum % 1 = 0 THEN N'topo'
            WHEN EXISTS (SELECT 1 FROM #Menu pai
                         JOIN [Identity].[SystemProfilePermission] sp2 ON sp2.[PermissionId] = pai.[Id] AND sp2.[SystemProfileId] = usp.[SystemProfileId]
                         WHERE pai.ChaveNum = FLOOR(m.ChaveNum)) THEN N'submenu'
            ELSE N'submenu sem o pai neste perfil (não aparece)' END AS NaBarra,
       CASE WHEN a.[Id] IS NOT NULL THEN N'ADMINISTRAÇÃO' ELSE N'' END AS Destaque,
       spp.[Id] AS SystemProfilePermissionId
FROM [Identity].[User] u
JOIN [Identity].[UserSystemProfile] usp ON usp.[UserId] = u.[UserID]
LEFT JOIN [Identity].[SystemProfile] s ON s.[Id] = usp.[SystemProfileId]
JOIN [Identity].[SystemProfilePermission] spp ON spp.[SystemProfileId] = usp.[SystemProfileId]
JOIN #Menu m ON m.[Id] = spp.[PermissionId]
LEFT JOIN @Admin a ON a.[Id] = m.[Id]
WHERE LOWER(LTRIM(RTRIM(u.[Email]))) = @Email
ORDER BY usp.[SystemProfileId], m.ChaveNum, m.[Id];

/* 4. Páginas de Administração liberadas em cada perfil da conta (a URL abre com o perfil escolhido) */
SELECT usp.[SystemProfileId], s.[Name] AS Perfil, p.[Id] AS PermissionId, p.[Url], CAST(p.[Description] AS NVARCHAR(200)) AS Descricao,
       N'ABRE pela URL com este perfil' AS Situacao, spp.[Id] AS SystemProfilePermissionId
FROM [Identity].[User] u
JOIN [Identity].[UserSystemProfile] usp ON usp.[UserId] = u.[UserID]
LEFT JOIN [Identity].[SystemProfile] s ON s.[Id] = usp.[SystemProfileId]
JOIN [Identity].[SystemProfilePermission] spp ON spp.[SystemProfileId] = usp.[SystemProfileId]
JOIN [Identity].[Permission] p ON p.[Id] = spp.[PermissionId] AND LOWER(p.[Type]) = N'frontend'
WHERE LOWER(LTRIM(RTRIM(u.[Email]))) = @Email
  AND EXISTS (SELECT 1 FROM @PaginasAdmin x WHERE LOWER(p.[Url]) = x.[Url] OR LOWER(p.[Url]) LIKE x.[Url] + N'/%')
ORDER BY usp.[SystemProfileId], p.[Url];

/* 5. Perfis do ambiente ligados ao menu ou às páginas de Administração */
SELECT spp.[SystemProfileId], s.[Name] AS Perfil, N'menu' AS Tipo, m.[Id] AS PermissionId, m.Chave, m.[Url], m.Texto,
       CASE WHEN spp.[SystemProfileId] = 1 THEN N'esperado' ELSE N'CONFERIR: Administração em perfil que não é o Administrador' END AS Situacao,
       spp.[Id] AS SystemProfilePermissionId
FROM #Menu m
JOIN @Admin a ON a.[Id] = m.[Id]
JOIN [Identity].[SystemProfilePermission] spp ON spp.[PermissionId] = m.[Id]
LEFT JOIN [Identity].[SystemProfile] s ON s.[Id] = spp.[SystemProfileId]
UNION ALL
SELECT spp.[SystemProfileId], s.[Name], N'página', p.[Id], p.[Key], p.[Url], CAST(p.[Description] AS NVARCHAR(400)),
       CASE WHEN spp.[SystemProfileId] = 1 THEN N'esperado' ELSE N'CONFERIR: página de Administração em perfil que não é o Administrador' END,
       spp.[Id]
FROM [Identity].[Permission] p
JOIN [Identity].[SystemProfilePermission] spp ON spp.[PermissionId] = p.[Id]
LEFT JOIN [Identity].[SystemProfile] s ON s.[Id] = spp.[SystemProfileId]
WHERE LOWER(p.[Type]) = N'frontend'
  AND EXISTS (SELECT 1 FROM @PaginasAdmin x WHERE LOWER(p.[Url]) = x.[Url] OR LOWER(p.[Url]) LIKE x.[Url] + N'/%')
ORDER BY 1, 3, 6;

/* 6. Resumo para a árvore de decisão (perfil Executivo da conta = Id 2 ou nome Executivo) */
DECLARE @QtdPerfis INT, @TemAdmin BIT, @TemExec BIT, @ExecMenu BIT, @ExecPagina BIT;
SELECT @QtdPerfis = COUNT(*),
       @TemAdmin = MAX(CASE WHEN usp.[SystemProfileId] = 1 OR s.[Name] LIKE N'Administrador%' THEN 1 ELSE 0 END),
       @TemExec = MAX(CASE WHEN usp.[SystemProfileId] = 2 OR s.[Name] = N'Executivo' THEN 1 ELSE 0 END)
FROM [Identity].[User] u
JOIN [Identity].[UserSystemProfile] usp ON usp.[UserId] = u.[UserID]
LEFT JOIN [Identity].[SystemProfile] s ON s.[Id] = usp.[SystemProfileId]
WHERE LOWER(LTRIM(RTRIM(u.[Email]))) = @Email;
SELECT @ExecMenu = CASE WHEN EXISTS (
           SELECT 1 FROM [Identity].[User] u
           JOIN [Identity].[UserSystemProfile] usp ON usp.[UserId] = u.[UserID]
           LEFT JOIN [Identity].[SystemProfile] s ON s.[Id] = usp.[SystemProfileId]
           JOIN [Identity].[SystemProfilePermission] spp ON spp.[SystemProfileId] = usp.[SystemProfileId]
           JOIN @Admin a ON a.[Id] = spp.[PermissionId] AND a.Topo = 1
           WHERE LOWER(LTRIM(RTRIM(u.[Email]))) = @Email AND (usp.[SystemProfileId] = 2 OR s.[Name] = N'Executivo')) THEN 1 ELSE 0 END,
       @ExecPagina = CASE WHEN EXISTS (
           SELECT 1 FROM [Identity].[User] u
           JOIN [Identity].[UserSystemProfile] usp ON usp.[UserId] = u.[UserID]
           LEFT JOIN [Identity].[SystemProfile] s ON s.[Id] = usp.[SystemProfileId]
           JOIN [Identity].[SystemProfilePermission] spp ON spp.[SystemProfileId] = usp.[SystemProfileId]
           JOIN [Identity].[Permission] p ON p.[Id] = spp.[PermissionId] AND LOWER(p.[Type]) = N'frontend'
           WHERE LOWER(LTRIM(RTRIM(u.[Email]))) = @Email AND (usp.[SystemProfileId] = 2 OR s.[Name] = N'Executivo')
             AND EXISTS (SELECT 1 FROM @PaginasAdmin x WHERE LOWER(p.[Url]) = x.[Url] OR LOWER(p.[Url]) LIKE x.[Url] + N'/%')) THEN 1 ELSE 0 END;
SELECT @Email AS Email, ISNULL(@QtdPerfis, 0) AS QtdPerfis,
       CASE WHEN @TemAdmin = 1 THEN N'SIM' ELSE N'não' END AS ContaTemAdministrador,
       CASE WHEN @ExecMenu = 1 THEN N'SIM' ELSE N'não' END AS ExecutivoTemMenuAdministracao,
       CASE WHEN @ExecPagina = 1 THEN N'SIM' ELSE N'não' END AS ExecutivoAbrePaginaAdministracao,
       CASE WHEN ISNULL(@QtdPerfis, 0) = 0 THEN N'usuário sem perfil ou não cadastrado'
            WHEN @ExecMenu = 1 AND @ExecPagina = 1 THEN N'dado do portal: o perfil Executivo tem o menu e as páginas de Administração (a página abre); conferir o mesmo no QA/produção'
            WHEN @ExecMenu = 1 THEN N'dado do portal: o perfil Executivo tem o menu Administração, sem as páginas (só menu; a página recusa)'
            WHEN @ExecPagina = 1 THEN N'dado do portal: o perfil Executivo abre página de Administração pela URL, sem o menu'
            WHEN @TemExec = 0 THEN N'a conta não tem o perfil Executivo: o selo Executivo não vem desta conta (conferir a conta usada no teste)'
            WHEN @TemAdmin = 1 THEN N'o perfil Executivo não tem Administração e a conta também é Administrador: selo Executivo com Administração = menu da escolha anterior (Administrador) na mesma sessão; sair, entrar e escolher Executivo'
            ELSE N'nenhum perfil da conta tem Administração: com o selo Executivo a barra não a mostra; sair, entrar e repetir; se continuar, conferir se o portal usa este banco' END AS Leitura;
