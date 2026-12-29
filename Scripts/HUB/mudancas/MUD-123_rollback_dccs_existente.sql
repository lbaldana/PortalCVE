SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-123 (rollback): desfaz só o que a MUD-123 criou (coluna DccsExistente e as 2 opções da lista DccsExistente).
-- Só com a API e o portal da versão anterior. Apaga as respostas de "DCCS existente?". Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'DccsExistente' AND [Opcao] IN (N'Sim', N'Não');
IF COL_LENGTH(N'HUB.HUBOpportunities', N'DccsExistente') IS NOT NULL
    ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [DccsExistente];
COMMIT TRANSACTION;
GO

-- A função de acesso (SELECT O.* em HUB.fn_GetOpportunitiesByUserAccess) guarda a lista de colunas da última compilação (o 52 a recompila
-- com estas colunas): sem recompilar, consultar a função depois de retirar a coluna dá o erro 4502.
IF OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess') IS NOT NULL
    EXEC sys.sp_refreshsqlmodule N'HUB.fn_GetOpportunitiesByUserAccess';
GO

SET NOEXEC OFF;
GO
