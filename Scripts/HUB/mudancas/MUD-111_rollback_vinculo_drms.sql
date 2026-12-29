SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-111 (rollback): Vinculado volta a Aprovado na lista e nas solicitações (troca 1 para 1, sem perda).
-- Só com a API e o portal da versão anterior. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Aprovado')
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Vinculado';
ELSE
    UPDATE [HUB].[ERSOpcoesEscolha] SET [Opcao] = N'Aprovado' WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Vinculado';
UPDATE [HUB].[HUBOpportunities] SET [ValidacaoDrmsHub] = N'Aprovado' WHERE [ValidacaoDrmsHub] = N'Vinculado';
PRINT N'MUD-111 rollback: solicitações de Vinculado para Aprovado: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
