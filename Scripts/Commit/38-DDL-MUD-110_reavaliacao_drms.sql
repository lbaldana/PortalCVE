SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-110: Reavaliação do DRMS (Abertura de novo engagement? e Número do engagement de origem)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-110_reavaliacao_drms.sql
-- Pré-requisitos: Scripts/HUB/01.
-- Idempotente. Nível de compatibilidade 120. Não altera dados das solicitações. Rollback: MUD-110_rollback_reavaliacao_drms.sql.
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

IF COL_LENGTH(N'HUB.HUBOpportunities', N'AberturaNovoEngagement') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [AberturaNovoEngagement] NVARCHAR(10) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroEngagementOrigem') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [NumeroEngagementOrigem] NVARCHAR(50) NULL;

COMMIT TRANSACTION;
GO

BEGIN TRANSACTION;

DECLARE @Origem NVARCHAR(100) = ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TipoRequisicao' ORDER BY [Id]), N'HUB');
DECLARE @Opcoes TABLE ([Ordem] INT, [Opcao] NVARCHAR(400));
INSERT INTO @Opcoes ([Ordem], [Opcao]) VALUES (1, N'Sim'), (2, N'Não');

MERGE [HUB].[ERSOpcoesEscolha] AS d
USING @Opcoes AS o ON d.[NomeInterno] = N'AberturaNovoEngagement' AND d.[Opcao] = o.[Opcao]
WHEN MATCHED AND d.[Ordem] <> o.[Ordem] THEN UPDATE SET [Ordem] = o.[Ordem]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, N'Abertura de novo engagement', N'AberturaNovoEngagement', N'AberturaNovoEngagement', N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL);
PRINT N'MUD-110: opções incluídas ou alteradas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: 2 colunas ok e lista com 2 opções.
SELECT N'AberturaNovoEngagement' AS Item, CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'AberturaNovoEngagement') IS NULL THEN N'FALTA' ELSE N'ok' END AS Situacao
UNION ALL SELECT N'NumeroEngagementOrigem', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroEngagementOrigem') IS NULL THEN N'FALTA' ELSE N'ok' END;
SELECT COUNT(*) AS Opcoes FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'AberturaNovoEngagement';
GO

SET NOEXEC OFF;
GO
