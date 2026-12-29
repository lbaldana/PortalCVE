SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-117: item de menu do formulário passa de "HUB Oportunidades" para "Hub - Solicitação"
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-117_menu_hub_solicitacao.sql
-- Altera só a descrição do item de menu /FormularioSolicitacao em Identity.Permission, e só quando ela ainda é "HUB Oportunidades".
-- Menu com outra descrição não é alterado (a conferência mostra o texto atual). URLs e vínculos com perfis não mudam.
-- Depois de rodar, os usuários precisam sair e entrar no portal (o menu fica na sessão).
-- Pré-requisitos: Scripts/HUB/06 (item de menu). Idempotente. Nível de compatibilidade 120. Rollback: MUD-117_rollback_menu_hub_solicitacao.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'[Identity].[Permission]', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta Identity.Permission. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

UPDATE [Identity].[Permission]
SET [Description] = N'Hub - Solicitação'
WHERE [Type] = N'menu' AND [Url] = N'/FormularioSolicitacao' AND [Description] = N'HUB Oportunidades';
PRINT N'MUD-117: itens de menu alterados: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

IF NOT EXISTS (SELECT 1 FROM [Identity].[Permission] WHERE [Type] = N'menu' AND [Url] = N'/FormularioSolicitacao')
    PRINT N'MUD-117: item de menu /FormularioSolicitacao não encontrado (rode antes o Scripts/HUB/06).';

COMMIT TRANSACTION;
GO

-- Conferência: 1 linha com Description = Hub - Solicitação. Outro texto: o menu já tinha descrição própria; avisar o TL.
SELECT [Key], [Url], [Description] FROM [Identity].[Permission] WHERE [Type] = N'menu' AND [Url] = N'/FormularioSolicitacao';
GO

SET NOEXEC OFF;
GO
