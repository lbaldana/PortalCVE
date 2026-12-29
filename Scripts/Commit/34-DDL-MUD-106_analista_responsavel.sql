SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-106: Analista responsável pelo atendimento
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-106_analista_responsavel.sql
-- Pré-requisitos: Scripts/HUB/01.
-- Idempotente. Nível de compatibilidade 120. Rollback: MUD-106_rollback_analista_responsavel.sql.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities ou HUB.ERSOpcoesEscolha. Rode antes o Scripts/HUB/01. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

BEGIN TRANSACTION;

IF COL_LENGTH(N'HUB.HUBOpportunities', N'AnalistaAtendimentoNome') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [AnalistaAtendimentoNome] NVARCHAR(255) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'AnalistaAtendimentoEmail') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [AnalistaAtendimentoEmail] NVARCHAR(255) NULL;

COMMIT TRANSACTION;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HUBOpportunities_AnalistaAtendimentoEmail' AND object_id = OBJECT_ID(N'HUB.HUBOpportunities'))
    CREATE NONCLUSTERED INDEX [IX_HUBOpportunities_AnalistaAtendimentoEmail] ON [HUB].[HUBOpportunities] ([AnalistaAtendimentoEmail]);
GO

-- Conferência: 3 linhas ok (2 colunas e o índice).
SELECT e.Item, CASE WHEN e.Existe = 1 THEN N'ok' ELSE N'FALTA' END AS Situacao
FROM (VALUES (N'AnalistaAtendimentoNome', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'AnalistaAtendimentoNome') IS NULL THEN 0 ELSE 1 END),
             (N'AnalistaAtendimentoEmail', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'AnalistaAtendimentoEmail') IS NULL THEN 0 ELSE 1 END),
             (N'IX_HUBOpportunities_AnalistaAtendimentoEmail', CASE WHEN EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_HUBOpportunities_AnalistaAtendimentoEmail' AND object_id = OBJECT_ID(N'HUB.HUBOpportunities')) THEN 1 ELSE 0 END)) e (Item, Existe);
GO

SET NOEXEC OFF;
GO
