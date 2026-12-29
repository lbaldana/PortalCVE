SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-117 (rollback): item de menu /FormularioSolicitacao volta de "Hub - Solicitação" para "HUB Oportunidades".
-- Só altera quando a descrição é a gravada pela MUD-117. Idempotente. Nível de compatibilidade 120.
-- Depois de rodar, os usuários precisam sair e entrar no portal.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'[Identity].[Permission]', N'U') IS NOT NULL
BEGIN
    UPDATE [Identity].[Permission]
    SET [Description] = N'HUB Oportunidades'
    WHERE [Type] = N'menu' AND [Url] = N'/FormularioSolicitacao' AND [Description] = N'Hub - Solicitação';
    PRINT N'MUD-117 (rollback): itens de menu alterados: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));
END
GO

SET NOEXEC OFF;
GO
