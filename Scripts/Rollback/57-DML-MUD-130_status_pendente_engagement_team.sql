SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-130 (rollback): retira a opção "Pendente Engagement Team" da lista StatusAtendimento quando nenhuma solicitação a usa.
-- Com solicitação usando o valor (inclusive excluída logicamente), a opção é mantida e as solicitações são listadas: nenhum status é
-- alterado (a versão anterior da tela mostra o valor gravado e a API o aceita sem troca).
-- Rodar só com a API e o portal da versão anterior, em ordem decrescente, cada script em janela nova. Idempotente.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL AND OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NOT NULL
   AND COL_LENGTH(N'HUB.HUBOpportunities', N'StatusAtendimento') IS NOT NULL
BEGIN
    BEGIN TRANSACTION;
    DELETE FROM [HUB].[ERSOpcoesEscolha]
    WHERE [NomeInterno] = N'StatusAtendimento' AND [Opcao] = N'Pendente Engagement Team'
      AND NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunities] o WHERE o.[StatusAtendimento] = N'Pendente Engagement Team');
    COMMIT TRANSACTION;
    SELECT o.[Id], o.[StatusSolicitacao], o.[ExclusaoLogica], N'opção mantida: solicitação com o status' AS Situacao
    FROM [HUB].[HUBOpportunities] o WHERE o.[StatusAtendimento] = N'Pendente Engagement Team';
    SELECT [Ordem], [Opcao] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'StatusAtendimento' ORDER BY [Ordem], [Id];
END
GO

SET NOEXEC OFF;
GO
