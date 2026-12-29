SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Pacote de banco para ambiente sem o HUB
   06 - Permissões e menu da tela de solicitações (Identity.Permission / Identity.SystemProfilePermission).
   - O portal bloqueia qualquer URL sem permissão "frontend" para o perfil logado. Este script cadastra as 15 URLs
     /FormularioSolicitacao/..., o item de menu /FormularioSolicitacao e o vínculo com os perfis. Idempotente.
   - AJUSTE ANTES DE RODAR: @MenuKey (chave numérica livre no menu) e os perfis em @Perfis.
     Para ver as chaves em uso: SELECT [Key], Url FROM Identity.Permission WHERE [Type] = 'menu' ORDER BY [Key];
   - O script confere a chave do menu e os perfis antes de gravar; se algo não bater, nada é gravado.
   - Depois de rodar, os usuários precisam sair e entrar no portal (as permissões ficam na sessão).
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @MenuKey   NVARCHAR(255) = N'9';               -- <<< chave livre no menu do ambiente
DECLARE @MenuDesc  NVARCHAR(MAX) = N'HUB Oportunidades';
DECLARE @Perfis TABLE (SystemProfileId INT PRIMARY KEY);
INSERT INTO @Perfis VALUES (1), (2), (3);              -- <<< Ids dos perfis que acessam a tela no ambiente

DECLARE @MenuUrl NVARCHAR(450) = N'/FormularioSolicitacao';

DECLARE @Urls TABLE (Url NVARCHAR(450) PRIMARY KEY, Descricao NVARCHAR(200));
INSERT INTO @Urls (Url, Descricao) VALUES
    (N'/FormularioSolicitacao',                   N'HUB - Lista de solicitações (rota padrão)'),
    (N'/FormularioSolicitacao/Index',             N'HUB - Lista de solicitações'),
    (N'/FormularioSolicitacao/Novo',              N'HUB - Nova solicitação'),
    (N'/FormularioSolicitacao/Editar/{id}',       N'HUB - Editar solicitação'),
    (N'/FormularioSolicitacao/Detalhes/{id}',     N'HUB - Detalhes da solicitação'),
    (N'/FormularioSolicitacao/Listar',            N'HUB - Listagem (JSON)'),
    (N'/FormularioSolicitacao/Resumo',            N'HUB - Contadores da lista (JSON)'),
    (N'/FormularioSolicitacao/Obter/{id}',        N'HUB - Obter solicitação (JSON)'),
    (N'/FormularioSolicitacao/SalvarRascunho',    N'HUB - Salvar rascunho (JSON)'),
    (N'/FormularioSolicitacao/Submeter',          N'HUB - Submeter (JSON)'),
    (N'/FormularioSolicitacao/Excluir/{id}',      N'HUB - Excluir (JSON)'),
    (N'/FormularioSolicitacao/Opcoes',            N'HUB - Opções de listas (JSON)'),
    (N'/FormularioSolicitacao/ServiceLines3',     N'HUB - Service Line L3 (JSON)'),
    (N'/FormularioSolicitacao/ServiceLines4',     N'HUB - Service Line L4 (JSON)'),
    (N'/FormularioSolicitacao/BuscarPessoas',     N'HUB - Busca de pessoas (JSON)');

/* conferências antes de gravar: chave do menu (só quando o menu ainda não existe) e perfis */
IF NOT EXISTS (SELECT 1 FROM [Identity].[Permission] WHERE [Type] = N'menu' AND [Url] = @MenuUrl)
BEGIN
    IF TRY_CAST(@MenuKey AS DECIMAL(9, 2)) IS NULL
    BEGIN RAISERROR('@MenuKey precisa ser numérica (ex.: 9 ou 9.1). Nada foi gravado.', 16, 1); RETURN; END
    IF EXISTS (SELECT 1 FROM [Identity].[Permission] WHERE [Type] = N'menu' AND [Key] = @MenuKey)
    BEGIN RAISERROR('@MenuKey já é usada por outro menu: escolha uma chave livre. Nada foi gravado.', 16, 1); RETURN; END
    IF @MenuKey LIKE N'%.%' AND NOT EXISTS (SELECT 1 FROM [Identity].[Permission] WHERE [Type] = N'menu'
                                             AND [Key] = CAST(FLOOR(TRY_CAST(@MenuKey AS DECIMAL(9, 2))) AS NVARCHAR(20)))
    BEGIN RAISERROR('@MenuKey é de submenu, mas o menu pai não existe. Nada foi gravado.', 16, 1); RETURN; END
END
IF EXISTS (SELECT 1 FROM @Perfis pf WHERE NOT EXISTS (SELECT 1 FROM [Identity].[SystemProfile] s WHERE s.Id = pf.SystemProfileId))
BEGIN RAISERROR('Algum perfil de @Perfis não existe em Identity.SystemProfile. Nada foi gravado.', 16, 1); RETURN; END

BEGIN TRAN;

/* permissões de página e de endpoint */
INSERT INTO [Identity].[Permission] ([Type], [Key], [Url], [Description])
SELECT N'frontend', N'Page', u.Url, u.Descricao
FROM @Urls u
WHERE NOT EXISTS (SELECT 1 FROM [Identity].[Permission] p WHERE p.[Type] = N'frontend' AND p.[Url] = u.Url);

/* item de menu */
IF NOT EXISTS (SELECT 1 FROM [Identity].[Permission] WHERE [Type] = N'menu' AND [Url] = @MenuUrl)
    INSERT INTO [Identity].[Permission] ([Type], [Key], [Url], [Description])
    VALUES (N'menu', @MenuKey, @MenuUrl, @MenuDesc);

/* vínculo com os perfis */
INSERT INTO [Identity].[SystemProfilePermission] ([SystemProfileId], [PermissionId])
SELECT pf.SystemProfileId, p.Id
FROM [Identity].[Permission] p
CROSS JOIN @Perfis pf
WHERE ((p.[Type] = N'frontend' AND p.[Url] IN (SELECT Url FROM @Urls))
    OR (p.[Type] = N'menu' AND p.[Url] = @MenuUrl))
  AND NOT EXISTS (SELECT 1 FROM [Identity].[SystemProfilePermission] sp
                  WHERE sp.SystemProfileId = pf.SystemProfileId AND sp.PermissionId = p.Id);

COMMIT;

/* conferência: perfis e quantas URLs da tela cada um tem (esperado 15 nos perfis de @Perfis) */
SELECT s.Id, s.[Name],
       (SELECT COUNT(*) FROM [Identity].[SystemProfilePermission] spp
        JOIN [Identity].[Permission] p ON p.Id = spp.PermissionId
        WHERE spp.SystemProfileId = s.Id AND p.[Type] = N'frontend' AND p.[Url] IN (SELECT Url FROM @Urls)) AS UrlsDaTela,
       (SELECT COUNT(*) FROM [Identity].[SystemProfilePermission] spp
        JOIN [Identity].[Permission] p ON p.Id = spp.PermissionId
        WHERE spp.SystemProfileId = s.Id AND p.[Type] = N'menu' AND p.[Url] = @MenuUrl) AS Menu
FROM [Identity].[SystemProfile] s ORDER BY s.Id;

PRINT '06_permissoes_menu_HUB concluído. Usuários precisam sair e entrar de novo (permissões ficam na sessão).';
