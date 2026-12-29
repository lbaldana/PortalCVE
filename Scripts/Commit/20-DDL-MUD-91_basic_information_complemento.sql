SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-91: Recurring com anos e valor por ano e Competidor (Basic Information e Related Details) em HUB.HUBOpportunities
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-91_basic_information_complemento.sql
-- Colunas novas (NULL; o rascunho aceita vazio):
--   RecurringAnos         INT           NULL - quantidade de anos do contrato (1 a 10); obrigatório no submit com Recurring = Yes
--   RecurringValoresJson  NVARCHAR(MAX) NULL - lista JSON com um valor por ano; todos obrigatórios no submit com Recurring = Yes
--   Competidor            NVARCHAR(255) NULL - texto livre; obrigatório no submit com Stage Closed Won ou Closed Lost
-- Restrição CK_HUBOpportunities_RecurringValoresJson: quando preenchida, a coluna guarda uma lista JSON "[...]" (sem ISJSON, nível 120).
-- Idempotente: só cria o que não existe. Não altera dados.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
BEGIN
    RAISERROR(N'HUB.HUBOpportunities não existe. Rode o Scripts/HUB/01 primeiro. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'RecurringAnos') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [RecurringAnos] INT NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'RecurringValoresJson') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [RecurringValoresJson] NVARCHAR(MAX) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'Competidor') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [Competidor] NVARCHAR(255) NULL;

COMMIT TRANSACTION;
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunities_RecurringValoresJson')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunities] ADD CONSTRAINT [CK_HUBOpportunities_RecurringValoresJson]
          CHECK ([RecurringValoresJson] IS NULL OR (LEFT([RecurringValoresJson], 1) = N''['' AND RIGHT([RecurringValoresJson], 1) = N'']''));');
PRINT N'MUD-91: colunas de Recurring e Competidor conferidas.';
GO

-- Conferência: 4 linhas ok (3 colunas e a restrição).
SELECT e.Item, e.Tipo AS Esperado,
       CASE WHEN e.Ordem = 4 THEN CASE WHEN EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = e.Item) THEN N'ok' ELSE N'FALTA' END
            WHEN c.column_id IS NULL THEN N'FALTA'
            WHEN c.is_nullable = 1 AND TYPE_NAME(c.user_type_id) = e.Tipo
                 AND (e.Tipo <> N'nvarchar' OR c.max_length = e.Tamanho) THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (1, N'RecurringAnos', N'int', NULL), (2, N'RecurringValoresJson', N'nvarchar', -1), (3, N'Competidor', N'nvarchar', 510),
             (4, N'CK_HUBOpportunities_RecurringValoresJson', N'CHECK', NULL)) e (Ordem, Item, Tipo, Tamanho)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = e.Item
ORDER BY e.Ordem;
GO

SET NOEXEC OFF;
GO
