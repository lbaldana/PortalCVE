SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-111: Vínculo do DRMS existente (a opção Aprovado passa a se chamar Vinculado)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-111_vinculo_drms.sql
-- Pré-requisitos: Scripts/HUB/01 e MUD-102 (lista ValidacaoDrmsHub).
-- Idempotente. Nível de compatibilidade 120. ALTERA DADOS: solicitações com Aprovado passam a Vinculado (troca 1 para 1).
-- Rollback: MUD-111_rollback_vinculo_drms.sql (troca de volta, sem perda).
-- Com a MUD-120 aplicada (lista com Aprovado e sem Pendente), não faz nada: rodar de novo não desfaz a MUD-120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
   OR COL_LENGTH(N'HUB.HUBOpportunities', N'ValidacaoDrmsHub') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities.ValidacaoDrmsHub ou HUB.ERSOpcoesEscolha. Rode antes o Scripts/HUB/01 e a MUD-102. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

IF EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Aprovado')
   AND NOT EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Pendente')
BEGIN
    PRINT N'MUD-111: MUD-120 já aplicada (lista com Aprovado e sem Pendente); nada a fazer.';
    SET NOEXEC ON;
END
GO

SELECT N'Antes' AS Momento, ISNULL([ValidacaoDrmsHub], N'(vazio)') AS Vinculo, COUNT(*) AS Solicitacoes
FROM [HUB].[HUBOpportunities] WHERE [UtilizarDrmsExistente] = N'Sim' GROUP BY [ValidacaoDrmsHub];
GO

BEGIN TRANSACTION;

IF EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Vinculado')
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Aprovado';
ELSE
    UPDATE [HUB].[ERSOpcoesEscolha] SET [Opcao] = N'Vinculado' WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Aprovado';

UPDATE [HUB].[HUBOpportunities] SET [ValidacaoDrmsHub] = N'Vinculado' WHERE [ValidacaoDrmsHub] = N'Aprovado';
PRINT N'MUD-111: solicitações de Aprovado para Vinculado: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: lista com Pendente, Vinculado e Reprovado; nenhuma solicitação com Aprovado.
SELECT [Ordem], [Opcao] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' ORDER BY [Ordem];
SELECT COUNT(*) AS AindaAprovado FROM [HUB].[HUBOpportunities] WHERE [ValidacaoDrmsHub] = N'Aprovado';
SELECT N'Depois' AS Momento, ISNULL([ValidacaoDrmsHub], N'(vazio)') AS Vinculo, COUNT(*) AS Solicitacoes
FROM [HUB].[HUBOpportunities] WHERE [UtilizarDrmsExistente] = N'Sim' GROUP BY [ValidacaoDrmsHub];
GO

SET NOEXEC OFF;
GO
