SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-107: permissões "frontend" das rotas novas da listagem (lista de analistas e exportação para Excel)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-107_permissoes_listagem.sql
-- Vincula as URLs aos mesmos perfis que já abrem /FormularioSolicitacao/Obter/{id} (Scripts/HUB/06). Sem a tabela de permissões ou sem perfil, só avisa.
-- Os usuários precisam sair e entrar no portal depois da execução. Não altera o script 06.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-107_rollback_permissoes_listagem.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'Identity.Permission', N'U') IS NULL OR OBJECT_ID(N'Identity.SystemProfilePermission', N'U') IS NULL
    PRINT N'Identity.Permission não encontrada: permissões da listagem NÃO gravadas.';
ELSE
BEGIN
    DECLARE @Urls TABLE (Url NVARCHAR(450) PRIMARY KEY, Descricao NVARCHAR(200));
    INSERT INTO @Urls (Url, Descricao) VALUES
        (N'/FormularioSolicitacao/Analistas', N'HUB - Lista de analistas responsáveis (JSON)'),
        (N'/FormularioSolicitacao/Exportar',  N'HUB - Exportar a listagem para Excel');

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

-- Conferência: 3 URLs com o mesmo número de perfis.
IF OBJECT_ID(N'Identity.Permission', N'U') IS NOT NULL
    SELECT p.[Url], COUNT(sp.SystemProfileId) AS Perfis
    FROM [Identity].[Permission] p
    LEFT JOIN [Identity].[SystemProfilePermission] sp ON sp.PermissionId = p.Id
    WHERE p.[Type] = N'frontend' AND p.[Url] IN (N'/FormularioSolicitacao/Obter/{id}', N'/FormularioSolicitacao/Analistas', N'/FormularioSolicitacao/Exportar')
    GROUP BY p.[Url] ORDER BY p.[Url];
GO
