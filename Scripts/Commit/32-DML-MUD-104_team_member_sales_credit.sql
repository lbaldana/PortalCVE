SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-104: papéis de sales credit do Team Member (None, Originator, Lead, Primary; seleção múltipla na tela)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-104_team_member_sales_credit.sql
-- Pré-requisitos: MUD-101. A opção "Originator Lead" sai da lista; membro já gravado com ela continua com o valor.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-104_rollback_team_member_sales_credit.sql.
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
DECLARE @Opcoes TABLE ([Ordem] INT, [Opcao] NVARCHAR(400));
INSERT INTO @Opcoes ([Ordem], [Opcao]) VALUES (1, N'None'), (2, N'Originator'), (3, N'Lead'), (4, N'Primary');

MERGE [HUB].[ERSOpcoesEscolha] AS d
USING @Opcoes AS o ON d.[NomeInterno] = N'TeamMemberPapelSalesCredit' AND d.[Opcao] = o.[Opcao]
WHEN MATCHED AND d.[Ordem] <> o.[Ordem] THEN UPDATE SET [Ordem] = o.[Ordem]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, N'Papel de sales credit', N'TeamMemberPapelSalesCredit', N'TeamMemberPapelSalesCredit', N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL)
WHEN NOT MATCHED BY SOURCE AND d.[NomeInterno] = N'TeamMemberPapelSalesCredit' THEN DELETE;
PRINT N'MUD-104: opções incluídas, alteradas ou retiradas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: 4 opções na ordem None, Originator, Lead, Primary.
SELECT [Ordem], [Opcao] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TeamMemberPapelSalesCredit' ORDER BY [Ordem];
GO

SET NOEXEC OFF;
GO
