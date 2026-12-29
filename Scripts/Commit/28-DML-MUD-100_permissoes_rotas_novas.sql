SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-100: permissões "frontend" das rotas novas do portal (comentários da solicitação)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-100_permissoes_rotas_novas.sql
-- Vincula as URLs aos mesmos perfis que já abrem /FormularioSolicitacao/Obter/{id} (Scripts/HUB/06). Sem a tabela de permissões ou sem perfil, só avisa e não grava nada.
-- Os usuários precisam sair e entrar no portal depois da execução. Não altera o script 06.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-100_rollback_permissoes_rotas_novas.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'Identity.Permission', N'U') IS NULL OR OBJECT_ID(N'Identity.SystemProfilePermission', N'U') IS NULL
    PRINT N'Identity.Permission não encontrada: permissões das rotas novas NÃO gravadas.';
ELSE
BEGIN
    DECLARE @Urls TABLE (Url NVARCHAR(450) PRIMARY KEY, Descricao NVARCHAR(200));
    INSERT INTO @Urls (Url, Descricao) VALUES
        (N'/FormularioSolicitacaoComentarios/Listar/{id}',  N'HUB - Comentários: listar (JSON)'),
        (N'/FormularioSolicitacaoComentarios/Incluir/{id}', N'HUB - Comentários: incluir (JSON)');

    DECLARE @Perfis TABLE (SystemProfileId INT PRIMARY KEY);
    INSERT INTO @Perfis (SystemProfileId)
    SELECT DISTINCT sp.SystemProfileId
    FROM [Identity].[SystemProfilePermission] sp
    JOIN [Identity].[Permission] p ON p.Id = sp.PermissionId
    WHERE p.[Type] = N'frontend' AND p.[Url] = N'/FormularioSolicitacao/Obter/{id}';

    IF NOT EXISTS (SELECT 1 FROM @Perfis)
        PRINT N'Nenhum perfil com /FormularioSolicitacao/Obter/{id}: rode o Scripts/HUB/06 antes. Permissões NÃO gravadas.';
    ELSE
    BEGIN
        BEGIN TRANSACTION;

        INSERT INTO [Identity].[Permission] ([Type], [Key], [Url], [Description])
        SELECT N'frontend', N'Page', u.Url, u.Descricao
        FROM @Urls u
        WHERE NOT EXISTS (SELECT 1 FROM [Identity].[Permission] p WHERE p.[Type] = N'frontend' AND p.[Url] = u.Url);
        PRINT N'Permissões novas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        INSERT INTO [Identity].[SystemProfilePermission] ([SystemProfileId], [PermissionId])
        SELECT pf.SystemProfileId, p.Id
        FROM [Identity].[Permission] p
        JOIN @Urls u ON u.Url = p.[Url]
        CROSS JOIN @Perfis pf
        WHERE p.[Type] = N'frontend'
          AND NOT EXISTS (SELECT 1 FROM [Identity].[SystemProfilePermission] sp WHERE sp.SystemProfileId = pf.SystemProfileId AND sp.PermissionId = p.Id);
        PRINT N'Vínculos novos com perfis: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        COMMIT TRANSACTION;
    END
END
GO

-- Conferência: 2 URLs, cada uma com os mesmos perfis de /FormularioSolicitacao/Obter/{id}.
IF OBJECT_ID(N'Identity.Permission', N'U') IS NOT NULL
    SELECT p.[Url], COUNT(sp.SystemProfileId) AS Perfis
    FROM [Identity].[Permission] p
    LEFT JOIN [Identity].[SystemProfilePermission] sp ON sp.PermissionId = p.Id
    WHERE p.[Type] = N'frontend' AND p.[Url] IN (N'/FormularioSolicitacao/Obter/{id}', N'/FormularioSolicitacaoComentarios/Listar/{id}', N'/FormularioSolicitacaoComentarios/Incluir/{id}')
    GROUP BY p.[Url] ORDER BY p.[Url];
GO
