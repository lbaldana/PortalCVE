SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-115: lista Tags com as 22 opções do Júpiter (seleção múltipla na tela)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-115_lista_tags.sql
-- Com opções na lista, o campo Tags deixa de ser texto livre e vira seleção múltipla gravada com "; ".
-- Valor já gravado fora da lista continua aparecendo e salvando. Só acrescenta ou reordena; não retira opções.
-- Pré-requisitos: Scripts/HUB/01.
-- Idempotente. Nível de compatibilidade 120. Não altera dados das solicitações. Rollback: MUD-115_rollback_lista_tags.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.ERSOpcoesEscolha. Rode antes o Scripts/HUB/01. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

DECLARE @Origem NVARCHAR(100) = ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TipoRequisicao' ORDER BY [Id]), N'HUB');
DECLARE @Opcoes TABLE ([Campo] NVARCHAR(200), [NomeInterno] NVARCHAR(200), [Ordem] INT, [Opcao] NVARCHAR(400));
INSERT INTO @Opcoes ([Campo], [NomeInterno], [Ordem], [Opcao]) VALUES
    (N'Tags', N'Tags', 1, N'BR-Innovation'),
    (N'Tags', N'Tags', 2, N'CFO-Program'),
    (N'Tags', N'Tags', 3, N'CIO Program'),
    (N'Tags', N'Tags', 4, N'Cross Border'),
    (N'Tags', N'Tags', 5, N'D-Influencers'),
    (N'Tags', N'Tags', 6, N'Deloitte Private / BMC'),
    (N'Tags', N'Tags', 7, N'Dot Hub'),
    (N'Tags', N'Tags', 8, N'Expansão comercial'),
    (N'Tags', N'Tags', 9, N'GIP'),
    (N'Tags', N'Tags', 10, N'IT Forum'),
    (N'Tags', N'Tags', 11, N'LAP'),
    (N'Tags', N'Tags', 12, N'LBP'),
    (N'Tags', N'Tags', 13, N'LCSP'),
    (N'Tags', N'Tags', 14, N'Monitor Deloitte 2026'),
    (N'Tags', N'Tags', 15, N'Portais de Notícias (Anuncios e Reportagens)'),
    (N'Tags', N'Tags', 16, N'Public Bid'),
    (N'Tags', N'Tags', 17, N'RFP'),
    (N'Tags', N'Tags', 18, N'RFP Embraer'),
    (N'Tags', N'Tags', 19, N'Sales Navigator'),
    (N'Tags', N'Tags', 20, N'Senior Growth advisor'),
    (N'Tags', N'Tags', 21, N'Smart Solution Center BR'),
    (N'Tags', N'Tags', 22, N'Tax White Space');

MERGE [HUB].[ERSOpcoesEscolha] AS d
USING @Opcoes AS o ON d.[NomeInterno] = o.[NomeInterno] AND d.[Opcao] = o.[Opcao]
WHEN MATCHED AND d.[Ordem] <> o.[Ordem] THEN UPDATE SET [Ordem] = o.[Ordem]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, o.[Campo], o.[NomeInterno], o.[NomeInterno], N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL);
PRINT N'MUD-115: opções incluídas ou reordenadas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: 1 linha com 22.
SELECT N'Tags' AS NomeInterno, COUNT(*) AS Opcoes FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'Tags';
GO

SET NOEXEC OFF;
GO
