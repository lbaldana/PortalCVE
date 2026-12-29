SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-124: Get to Green com os aspectos Pricing e Orals depois de Solution (17/11)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-124_get_to_green_pricing_orals.sql
-- Mesmo formato dos outros aspectos (colunas genéricas por pergunta, como SolutionQ1 a SolutionQ6): Status (lista G2G_Status, já existente),
-- perguntas Yes/No (Yes/No/Not applicable or allowable em duas do Pricing, lista G2G_YesNoNA), Commentary e Action Required (até 1000).
-- Registro antigo fica sem valor e abre com Not Yet Evaluated. Pré-requisitos: Scripts/HUB/01.
-- Idempotente. Nível de compatibilidade 120. Não altera dados existentes. Rollback: MUD-124_rollback_get_to_green_pricing_orals.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities. Rode antes o Scripts/HUB/01. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ1') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [PricingQ1] NVARCHAR(50) NULL;   -- Status do Pricing (lista G2G_Status)
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ2') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [PricingQ2] NVARCHAR(10) NULL;   -- Do we know the client's budget? (Yes/No)
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ3') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [PricingQ3] NVARCHAR(50) NULL;   -- Is our pricing at or below market...? (Yes/No/Not applicable or allowable)
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ4') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [PricingQ4] NVARCHAR(10) NULL;   -- Does our pricing reflect only the scope...? (Yes/No)
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ5') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [PricingQ5] NVARCHAR(50) NULL;   -- Have we considered fixed fee...? (Yes/No/Not applicable or allowable)
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ6') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [PricingQ6] NVARCHAR(1000) NULL;   -- Commentary
IF COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ7') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [PricingQ7] NVARCHAR(1000) NULL;   -- Action Required to Get to Green
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ1') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [OralsQ1] NVARCHAR(50) NULL;   -- Status do Orals (lista G2G_Status)
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ2') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [OralsQ2] NVARCHAR(10) NULL;   -- Will all our key delivery leaders...? (Yes/No)
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ3') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [OralsQ3] NVARCHAR(10) NULL;   -- Do our proposals and presentations include insights...? (Yes/No)
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ4') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [OralsQ4] NVARCHAR(10) NULL;   -- Have we planned at least one full day of rehearsal...? (Yes/No)
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ5') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [OralsQ5] NVARCHAR(1000) NULL;   -- Commentary
IF COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ6') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [OralsQ6] NVARCHAR(1000) NULL;   -- Action Required to Get to Green

COMMIT TRANSACTION;
GO

-- Conferência: 13 linhas ok.
SELECT N'PricingQ1' AS Item, CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ1') IS NULL THEN N'FALTA' ELSE N'ok' END AS Situacao
UNION ALL SELECT N'PricingQ2', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ2') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'PricingQ3', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ3') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'PricingQ4', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ4') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'PricingQ5', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ5') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'PricingQ6', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ6') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'PricingQ7', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'PricingQ7') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'OralsQ1', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ1') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'OralsQ2', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ2') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'OralsQ3', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ3') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'OralsQ4', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ4') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'OralsQ5', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ5') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'OralsQ6', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'OralsQ6') IS NULL THEN N'FALTA' ELSE N'ok' END;
GO

SET NOEXEC OFF;
GO
