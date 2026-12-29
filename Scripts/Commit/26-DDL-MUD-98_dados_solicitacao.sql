SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-98: dados da solicitação (ajustes da homologação)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-98_dados_solicitacao.sql
-- Pré-requisitos: Scripts/HUB/01 e 04.
-- Colunas novas em HUB.HUBOpportunities, todas aceitam nulo:
--   StatusCriacaoOportunidade, NumeroEngagementPai, NumeroEngagementAditivo, OportunidadeJaCriada, ValorAnualRecorrente.
-- Altera dados: preenche StatusCriacaoOportunidade = Inicial nas solicitações não excluídas ainda sem valor.
-- Listas (por NomeInterno + Opcao): TipoRequisicao (substitui as opções antigas), StatusCriacaoOportunidade, OportunidadeJaCriada.
-- Registro gravado com opção antiga de TipoRequisicao continua com o valor: a tela mostra como valor anterior.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-98_rollback_dados_solicitacao.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities ou HUB.ERSOpcoesEscolha. Rode antes o Scripts/HUB/01 e o 04. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusCriacaoOportunidade') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusCriacaoOportunidade] NVARCHAR(50) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroEngagementPai') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [NumeroEngagementPai] NVARCHAR(50) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroEngagementAditivo') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [NumeroEngagementAditivo] NVARCHAR(50) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OportunidadeJaCriada') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [OportunidadeJaCriada] NVARCHAR(10) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ValorAnualRecorrente') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ValorAnualRecorrente] DECIMAL(18,2) NULL;

COMMIT TRANSACTION;
GO

BEGIN TRANSACTION;

UPDATE [HUB].[HUBOpportunities] SET [StatusCriacaoOportunidade] = N'Inicial'
WHERE [StatusCriacaoOportunidade] IS NULL AND [ExclusaoLogica] = 0;
PRINT N'MUD-98: solicitações com status da criação preenchido: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

DECLARE @Origem NVARCHAR(100) = ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TipoRequisicao' ORDER BY [Id]), N'HUB');

DECLARE @Opcoes TABLE ([Campo] NVARCHAR(200), [NomeInterno] NVARCHAR(200), [Ordem] INT, [Opcao] NVARCHAR(400));
INSERT INTO @Opcoes ([Campo], [NomeInterno], [Ordem], [Opcao]) VALUES
    (N'Tipo de solicitacao', N'TipoRequisicao', 1, N'Oportunidade Local'),
    (N'Tipo de solicitacao', N'TipoRequisicao', 2, N'Oportunidade referida'),
    (N'Tipo de solicitacao', N'TipoRequisicao', 3, N'Reavaliação do DRMS'),
    (N'Tipo de solicitacao', N'TipoRequisicao', 4, N'Client retention'),
    (N'Tipo de solicitacao', N'TipoRequisicao', 5, N'Engagement filho'),
    (N'Tipo de solicitacao', N'TipoRequisicao', 6, N'Aditivo'),
    (N'Status da criacao da oportunidade', N'StatusCriacaoOportunidade', 1, N'Inicial'),
    (N'Status da criacao da oportunidade', N'StatusCriacaoOportunidade', 2, N'Hub'),
    (N'Status da criacao da oportunidade', N'StatusCriacaoOportunidade', 3, N'Gerente'),
    (N'Status da criacao da oportunidade', N'StatusCriacaoOportunidade', 4, N'Emissão'),
    (N'Status da criacao da oportunidade', N'StatusCriacaoOportunidade', 5, N'Finalizado'),
    (N'Status da criacao da oportunidade', N'StatusCriacaoOportunidade', 6, N'Não aplicável'),
    (N'A oportunidade ja foi criada', N'OportunidadeJaCriada', 1, N'Sim'),
    (N'A oportunidade ja foi criada', N'OportunidadeJaCriada', 2, N'Não');

MERGE [HUB].[ERSOpcoesEscolha] AS d
USING @Opcoes AS o ON d.[NomeInterno] = o.[NomeInterno] AND d.[Opcao] = o.[Opcao]
WHEN MATCHED AND (d.[Opcao] COLLATE Latin1_General_BIN <> o.[Opcao] OR d.[Ordem] <> o.[Ordem] OR d.[ValorPadrao] IS NOT NULL) THEN
    UPDATE SET [Opcao] = o.[Opcao], [Ordem] = o.[Ordem], [ValorPadrao] = NULL
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, o.[Campo], o.[NomeInterno], o.[NomeInterno], N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL)
WHEN NOT MATCHED BY SOURCE AND d.[NomeInterno] = N'TipoRequisicao' THEN
    DELETE;
PRINT N'MUD-98: opções de lista incluídas, alteradas ou retiradas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: 5 colunas ok; TipoRequisicao 6 opções, StatusCriacaoOportunidade 6, OportunidadeJaCriada 2; SemStatus = 0.
SELECT e.Item, e.Tipo AS Esperado,
       CASE WHEN c.column_id IS NULL THEN N'FALTA'
            WHEN c.is_nullable = 1 AND TYPE_NAME(c.user_type_id) = e.Tipo THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (N'StatusCriacaoOportunidade', N'nvarchar'), (N'NumeroEngagementPai', N'nvarchar'), (N'NumeroEngagementAditivo', N'nvarchar'),
             (N'OportunidadeJaCriada', N'nvarchar'), (N'ValorAnualRecorrente', N'decimal')) e (Item, Tipo)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = e.Item;

SELECT [NomeInterno], COUNT(*) AS Opcoes
FROM [HUB].[ERSOpcoesEscolha]
WHERE [NomeInterno] IN (N'TipoRequisicao', N'StatusCriacaoOportunidade', N'OportunidadeJaCriada')
GROUP BY [NomeInterno] ORDER BY [NomeInterno];

SELECT COUNT(*) AS SemStatus FROM [HUB].[HUBOpportunities] WHERE [StatusCriacaoOportunidade] IS NULL AND [ExclusaoLogica] = 0;
GO

SET NOEXEC OFF;
GO
