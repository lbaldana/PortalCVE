SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-73: permissão "frontend" da URL de consulta ao cadastro de clientes pelo formulário do HUB
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-73_permissao_consulta_cliente.sql
-- Vincula /FormularioSolicitacaoCliente/Consultar aos mesmos perfis que já abrem /FormularioSolicitacao/Obter/{id}
-- (Scripts/HUB/06). Sem a tabela de permissões ou sem perfil, só avisa e não grava nada.
-- Os usuários precisam sair e entrar no portal depois da execução.
-- Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'Identity.Permission', N'U') IS NULL OR OBJECT_ID(N'Identity.SystemProfilePermission', N'U') IS NULL
    PRINT N'Identity.Permission não encontrada: permissão da consulta de cliente NÃO gravada.';
ELSE
BEGIN
    DECLARE @Url NVARCHAR(450) = N'/FormularioSolicitacaoCliente/Consultar';

    DECLARE @Perfis TABLE (SystemProfileId INT PRIMARY KEY);
    INSERT INTO @Perfis (SystemProfileId)
    SELECT DISTINCT sp.SystemProfileId
    FROM [Identity].[SystemProfilePermission] sp
    JOIN [Identity].[Permission] p ON p.Id = sp.PermissionId
    WHERE p.[Type] = N'frontend' AND p.[Url] = N'/FormularioSolicitacao/Obter/{id}';

    IF NOT EXISTS (SELECT 1 FROM @Perfis)
        PRINT N'Nenhum perfil com /FormularioSolicitacao/Obter/{id}: rode o Scripts/HUB/06 antes. Permissão NÃO gravada.';
    ELSE
    BEGIN
        BEGIN TRANSACTION;

        INSERT INTO [Identity].[Permission] ([Type], [Key], [Url], [Description])
        SELECT N'frontend', N'Page', @Url, N'HUB - Consulta ao cadastro de clientes pelo documento (JSON)'
        WHERE NOT EXISTS (SELECT 1 FROM [Identity].[Permission] p WHERE p.[Type] = N'frontend' AND p.[Url] = @Url);
        PRINT N'Permissões novas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        INSERT INTO [Identity].[SystemProfilePermission] ([SystemProfileId], [PermissionId])
        SELECT pf.SystemProfileId, p.Id
        FROM [Identity].[Permission] p
        CROSS JOIN @Perfis pf
        WHERE p.[Type] = N'frontend' AND p.[Url] = @Url
          AND NOT EXISTS (SELECT 1 FROM [Identity].[SystemProfilePermission] sp
                          WHERE sp.SystemProfileId = pf.SystemProfileId AND sp.PermissionId = p.Id);
        PRINT N'Vínculos novos com perfis: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

        COMMIT TRANSACTION;
    END
END
GO

IF OBJECT_ID(N'Identity.Permission', N'U') IS NOT NULL
    SELECT p.[Url], COUNT(sp.SystemProfileId) AS Perfis
    FROM [Identity].[Permission] p
    LEFT JOIN [Identity].[SystemProfilePermission] sp ON sp.PermissionId = p.Id
    WHERE p.[Type] = N'frontend' AND p.[Url] = N'/FormularioSolicitacaoCliente/Consultar'
    GROUP BY p.[Url];
GO
