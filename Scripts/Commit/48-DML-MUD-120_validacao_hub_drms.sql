SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-120: Validação do HUB para DRMS existente (lista ValidacaoDrmsHub passa a Aprovado e Reprovado)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-120_validacao_hub_drms.sql
-- O campo volta para Dados para Oportunidade, ao lado do Número do DRMS. Vazio = aguardando a validação do HUB.
-- Lista: Vinculado volta a Aprovado (ou sai, se Aprovado já existir) e Pendente sai. Ordem: Aprovado 1, Reprovado 2.
-- ALTERA DADOS: solicitações com Vinculado passam a Aprovado; com Pendente ficam sem valor (aguardando). Mostra a contagem antes e depois.
-- Pré-requisitos: Scripts/HUB/01, MUD-102 e MUD-111. Publicar junto com a API e o portal desta versão (a API anterior recusa Aprovado).
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-120_rollback_validacao_hub_drms.sql.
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

-- Antes: solicitações por valor da validação (DRMS existente = Sim ou com valor gravado)
SELECT N'Antes' AS Momento, ISNULL([ValidacaoDrmsHub], N'(vazio)') AS Validacao, COUNT(*) AS Solicitacoes,
       SUM(CASE WHEN [StatusSolicitacao] = 2 THEN 1 ELSE 0 END) AS Submetidas
FROM [HUB].[HUBOpportunities] WHERE [UtilizarDrmsExistente] = N'Sim' OR [ValidacaoDrmsHub] IS NOT NULL GROUP BY [ValidacaoDrmsHub];
GO

BEGIN TRANSACTION;

DECLARE @Origem NVARCHAR(100) = ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' ORDER BY [Id]),
                                ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TipoRequisicao' ORDER BY [Id]), N'HUB'));

IF EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Aprovado')
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Vinculado';
ELSE
    UPDATE [HUB].[ERSOpcoesEscolha] SET [Opcao] = N'Aprovado' WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Vinculado';
DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Pendente';

DECLARE @Opcoes TABLE ([Ordem] INT, [Opcao] NVARCHAR(400));
INSERT INTO @Opcoes ([Ordem], [Opcao]) VALUES (1, N'Aprovado'), (2, N'Reprovado');
MERGE [HUB].[ERSOpcoesEscolha] AS d
USING @Opcoes AS o ON d.[NomeInterno] = N'ValidacaoDrmsHub' AND d.[Opcao] = o.[Opcao]
WHEN MATCHED AND d.[Ordem] <> o.[Ordem] THEN UPDATE SET [Ordem] = o.[Ordem]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, N'Validacao do HUB', N'ValidacaoDrmsHub', N'ValidacaoDrmsHub', N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL);

UPDATE [HUB].[HUBOpportunities] SET [ValidacaoDrmsHub] = N'Aprovado' WHERE [ValidacaoDrmsHub] = N'Vinculado';
PRINT N'MUD-120: solicitações de Vinculado para Aprovado: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));
UPDATE [HUB].[HUBOpportunities] SET [ValidacaoDrmsHub] = NULL WHERE [ValidacaoDrmsHub] = N'Pendente';
PRINT N'MUD-120: solicitações de Pendente para vazio (aguardando a validação do HUB): ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: lista com Aprovado (1) e Reprovado (2); AindaVinculado = 0 e AindaPendente = 0. Grade Depois com a mesma soma da grade Antes.
SELECT [Ordem], [Opcao] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' ORDER BY [Ordem];
SELECT (SELECT COUNT(*) FROM [HUB].[HUBOpportunities] WHERE [ValidacaoDrmsHub] = N'Vinculado')
       + (SELECT COUNT(*) FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Vinculado') AS AindaVinculado,
       (SELECT COUNT(*) FROM [HUB].[HUBOpportunities] WHERE [ValidacaoDrmsHub] = N'Pendente')
       + (SELECT COUNT(*) FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Pendente') AS AindaPendente;
SELECT N'Depois' AS Momento, ISNULL([ValidacaoDrmsHub], N'(vazio)') AS Validacao, COUNT(*) AS Solicitacoes,
       SUM(CASE WHEN [StatusSolicitacao] = 2 THEN 1 ELSE 0 END) AS Submetidas
FROM [HUB].[HUBOpportunities] WHERE [UtilizarDrmsExistente] = N'Sim' OR [ValidacaoDrmsHub] IS NOT NULL GROUP BY [ValidacaoDrmsHub];
GO

SET NOEXEC OFF;
GO
