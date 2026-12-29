SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-103: listas IMO_SGO e Tags (seleção múltipla)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-103_listas_sgo_tags.sql
-- As listas oficiais ainda não foram recebidas: este script não carrega nenhuma opção. Sem opções, os campos continuam texto livre na tela.
-- Quando as listas chegarem, incluir as linhas no bloco @Opcoes abaixo e rodar de novo. Só acrescenta ou reordena; não retira opções.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-103_rollback_listas_sgo_tags.sql.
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
-- Exemplo de linha:
-- INSERT INTO @Opcoes ([Campo], [NomeInterno], [Ordem], [Opcao]) VALUES (N'Tags', N'Tags', 1, N'Nome da tag'), (N'IMO/SGO', N'IMO_SGO', 1, N'Nome do SGO');

MERGE [HUB].[ERSOpcoesEscolha] AS d
USING @Opcoes AS o ON d.[NomeInterno] = o.[NomeInterno] AND d.[Opcao] = o.[Opcao]
WHEN MATCHED AND d.[Ordem] <> o.[Ordem] THEN UPDATE SET [Ordem] = o.[Ordem]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, o.[Campo], o.[NomeInterno], o.[NomeInterno], N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL);
PRINT N'MUD-103: opções de lista incluídas ou alteradas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: quantidade de opções por lista (vazio enquanto as listas não forem carregadas).
SELECT e.NomeInterno, COUNT(o.Id) AS Opcoes
FROM (VALUES (N'IMO_SGO'), (N'Tags')) e (NomeInterno)
LEFT JOIN [HUB].[ERSOpcoesEscolha] o ON o.[NomeInterno] = e.NomeInterno
GROUP BY e.NomeInterno ORDER BY e.NomeInterno;
GO

SET NOEXEC OFF;
GO
