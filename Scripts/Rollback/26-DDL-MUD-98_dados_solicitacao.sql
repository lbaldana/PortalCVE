SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-98 (rollback): desfaz só o que a MUD-98 criou
-- Retira as 5 colunas novas e as listas StatusCriacaoOportunidade e OportunidadeJaCriada e devolve as 7 opções do script 04 em TipoRequisicao.
-- Só com a API e o portal da versão anterior: esta versão lê as colunas. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities ou HUB.ERSOpcoesEscolha. Nada foi alterado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusCriacaoOportunidade') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [StatusCriacaoOportunidade];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroEngagementPai') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [NumeroEngagementPai];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'NumeroEngagementAditivo') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [NumeroEngagementAditivo];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OportunidadeJaCriada') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [OportunidadeJaCriada];
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ValorAnualRecorrente') IS NOT NULL ALTER TABLE [HUB].[HUBOpportunities] DROP COLUMN [ValorAnualRecorrente];

DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] IN (N'StatusCriacaoOportunidade', N'OportunidadeJaCriada');

DECLARE @Origem NVARCHAR(100) = ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TipoRequisicao' ORDER BY [Id]), N'ERS');
DECLARE @Opcoes TABLE ([Ordem] INT, [Opcao] NVARCHAR(400));
INSERT INTO @Opcoes ([Ordem], [Opcao]) VALUES
    (1, N'Nova Oportunidade Local'), (2, N'Nova Oportunidade IWRF'), (3, N'Reavaliação de DRMS'), (4, N'Aditivo de Valor'),
    (5, N'Engagement Filho'), (6, N'Projeto Interno'), (7, N'Client Retention');

MERGE [HUB].[ERSOpcoesEscolha] AS d
USING @Opcoes AS o ON d.[NomeInterno] = N'TipoRequisicao' AND d.[Opcao] = o.[Opcao]
WHEN MATCHED THEN UPDATE SET [Opcao] = o.[Opcao], [Ordem] = o.[Ordem], [ValorPadrao] = N'Nova Oportunidade Local'
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, N'Tipo Requisicao', N'TipoRequisicao', N'TipoRequisicao', N'Escolha', 0, N'Nova Oportunidade Local', 0, o.[Ordem], o.[Opcao], NULL)
WHEN NOT MATCHED BY SOURCE AND d.[NomeInterno] = N'TipoRequisicao' THEN DELETE;

COMMIT TRANSACTION;
GO

SELECT [NomeInterno], COUNT(*) AS Opcoes
FROM [HUB].[ERSOpcoesEscolha]
WHERE [NomeInterno] IN (N'TipoRequisicao', N'StatusCriacaoOportunidade', N'OportunidadeJaCriada')
GROUP BY [NomeInterno] ORDER BY [NomeInterno];
GO

SET NOEXEC OFF;
GO
