SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-105: Status da solicitação (atendimento do HUB)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-105_status_solicitacao.sql
-- Pré-requisitos: Scripts/HUB/01.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-105_rollback_status_solicitacao.sql.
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

IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusAtendimento') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusAtendimento] NVARCHAR(50) NULL;

COMMIT TRANSACTION;
GO

BEGIN TRANSACTION;

-- Altera dados: submetidas existentes começam em Aguardando atendimento
UPDATE [HUB].[HUBOpportunities] SET [StatusAtendimento] = N'Aguardando atendimento'
WHERE [StatusAtendimento] IS NULL AND [StatusSolicitacao] = 2 AND [ExclusaoLogica] = 0;
PRINT N'MUD-105: submetidas com status preenchido: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

DECLARE @Origem NVARCHAR(100) = ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TipoRequisicao' ORDER BY [Id]), N'HUB');
DECLARE @Opcoes TABLE ([Ordem] INT, [Opcao] NVARCHAR(400));
INSERT INTO @Opcoes ([Ordem], [Opcao]) VALUES (1, N'Aguardando atendimento'), (2, N'Em atendimento'), (3, N'Suspensa'), (4, N'Cancelada'), (5, N'Concluída');

MERGE [HUB].[ERSOpcoesEscolha] AS d
USING @Opcoes AS o ON d.[NomeInterno] = N'StatusAtendimento' AND d.[Opcao] = o.[Opcao]
WHEN MATCHED AND d.[Ordem] <> o.[Ordem] THEN UPDATE SET [Ordem] = o.[Ordem]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, N'Status da solicitacao', N'StatusAtendimento', N'StatusAtendimento', N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL);
PRINT N'MUD-105: opções incluídas ou alteradas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: coluna ok, lista com 5 opções e SemStatus = 0.
SELECT N'StatusAtendimento' AS Item, CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'StatusAtendimento') IS NULL THEN N'FALTA' ELSE N'ok' END AS Situacao;
SELECT COUNT(*) AS Opcoes FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'StatusAtendimento';
SELECT COUNT(*) AS SemStatus FROM [HUB].[HUBOpportunities] WHERE [StatusAtendimento] IS NULL AND [StatusSolicitacao] = 2 AND [ExclusaoLogica] = 0;
GO

SET NOEXEC OFF;
GO
