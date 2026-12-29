SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-123: pergunta "DCCS existente?" na aba Independência (17/11)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-123_dccs_existente.sql
-- Coluna DccsExistente NVARCHAR(3) NULL (grava o texto Sim ou Não) e a lista DccsExistente (Sim, Não) em HUB.ERSOpcoesEscolha.
-- Sim: Número DCCS e anexo DCCS - Resultado obrigatórios para finalizar; Não: descrições PT e EN obrigatórias para finalizar (regra na API).
-- Registro antigo fica sem resposta: nada novo é exigido até alguém responder.
-- Pré-requisitos: Scripts/HUB/01.
-- Idempotente. Nível de compatibilidade 120. Não altera dados existentes. Rollback: MUD-123_rollback_dccs_existente.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities ou HUB.ERSOpcoesEscolha. Rode antes o Scripts/HUB/01. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'DccsExistente') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [DccsExistente] NVARCHAR(3) NULL;

DECLARE @Origem NVARCHAR(100) = ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TipoRequisicao' ORDER BY [Id]), N'HUB');
DECLARE @Opcoes TABLE ([Campo] NVARCHAR(200), [NomeInterno] NVARCHAR(200), [Ordem] INT, [Opcao] NVARCHAR(400));
INSERT INTO @Opcoes ([Campo], [NomeInterno], [Ordem], [Opcao]) VALUES
    (N'DCCS existente?', N'DccsExistente', 1, N'Sim'),
    (N'DCCS existente?', N'DccsExistente', 2, N'Não');

MERGE [HUB].[ERSOpcoesEscolha] AS d
USING @Opcoes AS o ON d.[NomeInterno] = o.[NomeInterno] AND d.[Opcao] = o.[Opcao]
WHEN MATCHED AND d.[Ordem] <> o.[Ordem] THEN UPDATE SET [Ordem] = o.[Ordem]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, o.[Campo], o.[NomeInterno], o.[NomeInterno], N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL);
PRINT N'MUD-123: opções incluídas ou reordenadas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: 2 linhas ok.
SELECT N'Coluna DccsExistente' AS Item, CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'DccsExistente') IS NULL THEN N'FALTA' ELSE N'ok' END AS Situacao
UNION ALL
SELECT N'Lista DccsExistente (Sim, Não)', CASE WHEN (SELECT COUNT(*) FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'DccsExistente' AND [Opcao] IN (N'Sim', N'Não')) = 2 THEN N'ok' ELSE N'FALTA' END;
GO

SET NOEXEC OFF;
GO
