SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-90: Framework Agreement (Opportunity Details) em HUB.HUBOpportunities
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-90_framework_agreement.sql
-- Colunas novas (NULL; o rascunho aceita vazio):
--   ExpectedFrameworkAmount     DECIMAL(18,2) NULL - obrigatório no submit quando "Is this a Parent Framework Agreement?" = Yes
--   FrameworkStartDate          DATE          NULL - Framework Duration Start Date (idem)
--   FrameworkEndDate            DATE          NULL - Framework Duration End Date (idem; não pode ser antes do início)
--   FrameworkParentOpportunity  NVARCHAR(255) NULL - código da oportunidade Parent; obrigatório quando Child = Yes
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

IF COL_LENGTH(N'HUB.HUBOpportunities', N'ExpectedFrameworkAmount') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ExpectedFrameworkAmount] DECIMAL(18,2) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'FrameworkStartDate') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [FrameworkStartDate] DATE NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'FrameworkEndDate') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [FrameworkEndDate] DATE NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'FrameworkParentOpportunity') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [FrameworkParentOpportunity] NVARCHAR(255) NULL;

COMMIT TRANSACTION;
PRINT N'MUD-90: colunas do Framework Agreement conferidas.';
GO

-- Conferência: 4 linhas ok.
SELECT e.Coluna, TYPE_NAME(c.user_type_id) AS Tipo, c.max_length AS Tamanho, c.precision AS Precisao, c.scale AS Escala, c.is_nullable AS AceitaNulo,
       CASE WHEN c.column_id IS NULL THEN N'FALTA'
            WHEN c.is_nullable = 1 AND TYPE_NAME(c.user_type_id) = e.Tipo
                 AND (e.Tipo <> N'decimal' OR (c.precision = 18 AND c.scale = 2))
                 AND (e.Tipo <> N'nvarchar' OR c.max_length = 510) THEN N'ok'
            ELSE N'DIVERGE' END AS Situacao
FROM (VALUES (1, N'ExpectedFrameworkAmount', N'decimal'), (2, N'FrameworkStartDate', N'date'),
             (3, N'FrameworkEndDate', N'date'), (4, N'FrameworkParentOpportunity', N'nvarchar')) e (Ordem, Coluna, Tipo)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND c.name = e.Coluna
ORDER BY e.Ordem;
GO

SET NOEXEC OFF;
GO
