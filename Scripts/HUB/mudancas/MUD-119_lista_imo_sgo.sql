SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-119: lista IMO_SGO com as 7 opções pedidas em 15/11 (lista suspensa de uma opção na tela, como no Júpiter)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-119_lista_imo_sgo.sql
-- Com opções na lista, o campo IMO/SGO deixa de ser texto livre. Valor já gravado fora da lista continua aparecendo como valor anterior.
-- Só acrescenta ou reordena; não retira opções. Não altera o IMO/SGO gravado nas solicitações.
-- 23/11 (MUD-126, script 53): o 53 troca "one" por "None"; depois dele, rodar o 47 de novo não recria "one".
-- Pré-requisitos: Scripts/HUB/01.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-119_rollback_lista_imo_sgo.sql.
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
    (N'IMO/SGO', N'IMO_SGO', 1, N'one'),
    (N'IMO/SGO', N'IMO_SGO', 2, N'GenAI - Inteligência Artificial Generativa'),
    (N'IMO/SGO', N'IMO_SGO', 3, N'GRC - Governance, Risk & Compliance'),
    (N'IMO/SGO', N'IMO_SGO', 4, N'IA - Inteligência Artificial'),
    (N'IMO/SGO', N'IMO_SGO', 5, N'Operate'),
    (N'IMO/SGO', N'IMO_SGO', 6, N'Reforma Tributária'),
    (N'IMO/SGO', N'IMO_SGO', 7, N'Sustainability and Infrastructure');
IF EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'IMO_SGO' AND [Opcao] = N'None' COLLATE Latin1_General_CS_AS)
    DELETE FROM @Opcoes WHERE [Opcao] = N'one';

MERGE [HUB].[ERSOpcoesEscolha] AS d
USING @Opcoes AS o ON d.[NomeInterno] = o.[NomeInterno] AND d.[Opcao] = o.[Opcao]
WHEN MATCHED AND d.[Ordem] <> o.[Ordem] THEN UPDATE SET [Ordem] = o.[Ordem]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, o.[Campo], o.[NomeInterno], o.[NomeInterno], N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL);
PRINT N'MUD-119: opções incluídas ou reordenadas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: 1 linha com 7 (ou mais, se o ambiente já tinha outras opções de IMO_SGO).
SELECT N'IMO_SGO' AS NomeInterno, COUNT(*) AS Opcoes FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'IMO_SGO';
GO

SET NOEXEC OFF;
GO
