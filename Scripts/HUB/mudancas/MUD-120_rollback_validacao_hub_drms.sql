SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-120 (rollback): lista ValidacaoDrmsHub volta a Pendente, Vinculado e Reprovado (estado da MUD-111).
-- Solicitações: Aprovado volta a Vinculado; DRMS existente = Sim sem valor volta a Pendente (na versão anterior, vazio e Pendente
-- têm o mesmo efeito, e ela grava Pendente ao salvar). Rodar só com a API e o portal da versão anterior.
-- Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
   OR COL_LENGTH(N'HUB.HUBOpportunities', N'ValidacaoDrmsHub') IS NULL
BEGIN
    PRINT N'MUD-120 (rollback): nada a desfazer.';
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

DECLARE @Origem NVARCHAR(100) = ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' ORDER BY [Id]),
                                ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TipoRequisicao' ORDER BY [Id]), N'HUB'));

IF EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Vinculado')
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Aprovado';
ELSE
    UPDATE [HUB].[ERSOpcoesEscolha] SET [Opcao] = N'Vinculado' WHERE [NomeInterno] = N'ValidacaoDrmsHub' AND [Opcao] = N'Aprovado';

DECLARE @Opcoes TABLE ([Ordem] INT, [Opcao] NVARCHAR(400));
INSERT INTO @Opcoes ([Ordem], [Opcao]) VALUES (1, N'Pendente'), (2, N'Vinculado'), (3, N'Reprovado');
MERGE [HUB].[ERSOpcoesEscolha] AS d
USING @Opcoes AS o ON d.[NomeInterno] = N'ValidacaoDrmsHub' AND d.[Opcao] = o.[Opcao]
WHEN MATCHED AND d.[Ordem] <> o.[Ordem] THEN UPDATE SET [Ordem] = o.[Ordem]
WHEN NOT MATCHED BY TARGET THEN
    INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
    VALUES (@Origem, N'Validacao do DRMS', N'ValidacaoDrmsHub', N'ValidacaoDrmsHub', N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL);

UPDATE [HUB].[HUBOpportunities] SET [ValidacaoDrmsHub] = N'Vinculado' WHERE [ValidacaoDrmsHub] = N'Aprovado';
PRINT N'MUD-120 (rollback): solicitações de Aprovado para Vinculado: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));
UPDATE [HUB].[HUBOpportunities] SET [ValidacaoDrmsHub] = N'Pendente' WHERE [ValidacaoDrmsHub] IS NULL AND [UtilizarDrmsExistente] = N'Sim';
PRINT N'MUD-120 (rollback): solicitações sem validação para Pendente: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

-- Conferência: lista Pendente, Vinculado e Reprovado; nenhuma solicitação com Aprovado.
SELECT [Ordem], [Opcao] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub' ORDER BY [Ordem];
SELECT COUNT(*) AS AindaAprovado FROM [HUB].[HUBOpportunities] WHERE [ValidacaoDrmsHub] = N'Aprovado';
GO

SET NOEXEC OFF;
GO
