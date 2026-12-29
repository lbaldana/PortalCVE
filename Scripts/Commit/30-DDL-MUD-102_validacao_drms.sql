SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-102: Validação do DRMS pelo HUB
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-102_validacao_drms.sql
-- Pré-requisitos: Scripts/HUB/01 e MUD-24.
-- Coluna nova HUB.HUBOpportunities.ValidacaoDrmsHub NVARCHAR(20) NULL e lista ValidacaoDrmsHub. Não altera dados das solicitações.
-- A lista só é criada quando ainda não tem opção nenhuma: depois da MUD-111 e da MUD-120, rodar de novo não a altera.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-102_rollback_validacao_drms.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities ou HUB.ERSOpcoesEscolha. Rode antes o Scripts/HUB/01. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'ValidacaoDrmsHub') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ValidacaoDrmsHub] NVARCHAR(20) NULL;

DECLARE @Origem NVARCHAR(100) = ISNULL((SELECT TOP 1 [Lista] FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'TipoRequisicao' ORDER BY [Id]), N'HUB');
DECLARE @Opcoes TABLE ([Ordem] INT, [Opcao] NVARCHAR(400));
INSERT INTO @Opcoes ([Ordem], [Opcao]) VALUES (1, N'Pendente'), (2, N'Aprovado'), (3, N'Reprovado');

IF NOT EXISTS (SELECT 1 FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub')
BEGIN
    MERGE [HUB].[ERSOpcoesEscolha] AS d
    USING @Opcoes AS o ON d.[NomeInterno] = N'ValidacaoDrmsHub' AND d.[Opcao] = o.[Opcao]
    WHEN MATCHED AND d.[Ordem] <> o.[Ordem] THEN UPDATE SET [Ordem] = o.[Ordem]
    WHEN NOT MATCHED BY TARGET THEN
        INSERT ([Lista], [Campo], [NomeInterno], [ColunaTabela], [TipoCampo], [Obrigatorio], [ValorPadrao], [PermitePreenchimento], [Ordem], [Opcao], [OpcaoPai])
        VALUES (@Origem, N'Validacao do DRMS', N'ValidacaoDrmsHub', N'ValidacaoDrmsHub', N'Picklist', 0, NULL, 0, o.[Ordem], o.[Opcao], NULL);
    PRINT N'MUD-102: opções de lista incluídas ou alteradas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));
END
ELSE
    PRINT N'MUD-102: lista ValidacaoDrmsHub já existe; não alterada.';

COMMIT TRANSACTION;
GO

-- Conferência: 1 linha ok e lista com 3 opções (2 depois da MUD-120: Aprovado e Reprovado).
SELECT N'ValidacaoDrmsHub' AS Item, CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'ValidacaoDrmsHub') IS NULL THEN N'FALTA' ELSE N'ok' END AS Situacao;
SELECT COUNT(*) AS Opcoes FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] = N'ValidacaoDrmsHub';
GO

SET NOEXEC OFF;
GO
