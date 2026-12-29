SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-104 (rollback): volta a lista de sales credit para None, Originator Lead e Primary (estado da MUD-101).
-- Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
BEGIN
    BEGIN TRANSACTION;
    DECLARE @Origem NVARCHAR(100) = ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TipoRequisicao' ORDER BY [Id]), N'HUB');
    DECLARE @Opcoes TABLE ([Ordem] INT, [Opcao] NVARCHAR(400));
    INSERT INTO @Opcoes ([Ordem], [Opcao]) VALUES (1, N'None'), (2, N'Originator Lead'), (3, N'Primary');
    MERGE [HUB].[ERSOpcoesEscolha] AS d
    USING @Opcoes AS o ON d.[NomeInterno] = N'TeamMemberPapelSalesCredit' AND d.[Opcao] = o.[Opcao]
    WHEN MATCHED AND d.[Ordem] <> o.[Ordem] THEN UPDATE SET [Ordem] = o.[Ordem]
    WHEN NOT MATCHED BY TARGET THEN
        INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
        VALUES (@Origem, N'Papel de sales credit', N'TeamMemberPapelSalesCredit', N'TeamMemberPapelSalesCredit', N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL)
    WHEN NOT MATCHED BY SOURCE AND d.[NomeInterno] = N'TeamMemberPapelSalesCredit' THEN DELETE;
    COMMIT TRANSACTION;
END
GO

SET NOEXEC OFF;
GO
