SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Sustentação 03: acesso de um usuário à tela de solicitações (SOMENTE LEITURA)
   Uso: informar @Email e rodar tudo (F5). Resultados:
     1. O usuário (existe, está ativo) e os perfis dele.
     2. Para cada perfil, as URLs da tela que faltam (vazio = perfil completo).
     3. Itens de menu da tela em cada perfil, em qualquer forma (/FormularioSolicitacao, /HUB/Index, outra URL ou o texto antigo).
        'ok' = item principal; 'item extra da mesma tela' o portal não mostra no topo; 'conferir' = outro item, ver com o suporte.
     4. Permissões da tela repetidas (mesma URL cadastrada mais de uma vez).
   As permissões são carregadas no login: depois de qualquer correção, o usuário precisa sair e entrar.
   ===================================================================================== */
SET NOCOUNT ON;
DECLARE @Email NVARCHAR(255) = N'informe.o.email@empresa.com';   -- <<< e-mail do usuário

DECLARE @Urls TABLE (Url NVARCHAR(450) PRIMARY KEY);
INSERT INTO @Urls VALUES (N'/FormularioSolicitacao'),(N'/FormularioSolicitacao/Index'),(N'/FormularioSolicitacao/Novo'),
    (N'/FormularioSolicitacao/Editar/{id}'),(N'/FormularioSolicitacao/Detalhes/{id}'),(N'/FormularioSolicitacao/Listar'),
    (N'/FormularioSolicitacao/Resumo'),(N'/FormularioSolicitacao/Obter/{id}'),(N'/FormularioSolicitacao/SalvarRascunho'),
    (N'/FormularioSolicitacao/Submeter'),(N'/FormularioSolicitacao/Excluir/{id}'),(N'/FormularioSolicitacao/Opcoes'),
    (N'/FormularioSolicitacao/ServiceLines3'),(N'/FormularioSolicitacao/ServiceLines4'),(N'/FormularioSolicitacao/BuscarPessoas');

/* 1. Usuário e perfis */
IF NOT EXISTS (SELECT 1 FROM [Identity].[User] WHERE Email = @Email)
    SELECT @Email AS Email, N'Usuário não cadastrado no portal (Identity.User)' AS Situacao;
ELSE
    SELECT u.UserID, u.Email, u.Name AS Nome, u.IsActive AS Ativo, usp.SystemProfileId, s.Name AS Perfil,
           CASE WHEN u.IsActive = 0 THEN N'usuário inativo'
                WHEN usp.SystemProfileId IS NULL THEN N'usuário sem perfil'
                ELSE 'ok' END AS Situacao
    FROM [Identity].[User] u
    LEFT JOIN [Identity].[UserSystemProfile] usp ON usp.UserId = u.UserID
    LEFT JOIN [Identity].[SystemProfile] s ON s.Id = usp.SystemProfileId
    WHERE u.Email = @Email;

/* 2. URLs da tela que faltam em cada perfil do usuário */
SELECT usp.SystemProfileId, s.Name AS Perfil, x.Url AS UrlQueFalta
FROM [Identity].[User] u
JOIN [Identity].[UserSystemProfile] usp ON usp.UserId = u.UserID
JOIN [Identity].[SystemProfile] s ON s.Id = usp.SystemProfileId
CROSS JOIN @Urls x
WHERE u.Email = @Email
  AND NOT EXISTS (SELECT 1 FROM [Identity].[Permission] p
                  JOIN [Identity].[SystemProfilePermission] spp ON spp.PermissionId = p.Id
                  WHERE p.[Type] = N'frontend' AND p.Url = x.Url AND spp.SystemProfileId = usp.SystemProfileId)
ORDER BY usp.SystemProfileId, x.Url;

/* 3. Menu do HUB nos perfis do usuário */
SELECT usp.SystemProfileId, s.Name AS Perfil, p.Id AS PermissionId, p.[Key] AS ChaveMenu, p.Url, CAST(p.[Description] AS NVARCHAR(200)) AS Texto,
       CASE WHEN p.Url = N'/FormularioSolicitacao' THEN 'ok'
            WHEN p.Url LIKE N'/FormularioSolicitacao/%' OR p.Url IN (N'/HUB', N'/HUB/Index') OR p.Url LIKE N'http%/FormularioSolicitacao%'
                THEN 'item extra da mesma tela (o portal mostra um só item de topo, Hub - Solicitação)'
            ELSE 'conferir' END AS Situacao
FROM [Identity].[User] u
JOIN [Identity].[UserSystemProfile] usp ON usp.UserId = u.UserID
JOIN [Identity].[SystemProfile] s ON s.Id = usp.SystemProfileId
JOIN [Identity].[SystemProfilePermission] spp ON spp.SystemProfileId = usp.SystemProfileId
JOIN [Identity].[Permission] p ON p.Id = spp.PermissionId AND p.[Type] = N'menu'
   AND (p.Url LIKE N'%FormularioSolicitacao%' OR p.Url LIKE N'%/HUB%'
        OR CAST(p.[Description] AS NVARCHAR(200)) IN (N'Hub - Solicitação', N'HUB Oportunidades'))
WHERE u.Email = @Email
ORDER BY usp.SystemProfileId, p.Url;

SELECT CASE WHEN EXISTS (
    SELECT 1 FROM [Identity].[User] u
    JOIN [Identity].[UserSystemProfile] usp ON usp.UserId = u.UserID
    JOIN [Identity].[SystemProfilePermission] spp ON spp.SystemProfileId = usp.SystemProfileId
    JOIN [Identity].[Permission] p ON p.Id = spp.PermissionId AND p.[Type] = N'menu' AND p.Url = N'/FormularioSolicitacao'
    WHERE u.Email = @Email) THEN N'ok: algum perfil do usuário tem o menu da tela'
    ELSE N'FALTA: nenhum perfil do usuário tem o menu /FormularioSolicitacao' END AS Menu;

/* 4. Permissões da tela repetidas */
SELECT p.[Type], p.Url, COUNT(*) AS Vezes, MIN(p.Id) AS PrimeiroId, MAX(p.Id) AS UltimoId
FROM [Identity].[Permission] p
WHERE p.Url LIKE N'/FormularioSolicitacao%' OR p.Url LIKE N'/HUB%'
GROUP BY p.[Type], p.Url HAVING COUNT(*) > 1;
