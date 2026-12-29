SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-114: campos da homologação de Independência e Risco-DRMS (12/11)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-114_campos_rodada_12_11.sql
-- Status em texto livre do HUB em Independência, Risco-DRMS e Orçamento; Independência: descrição da oportunidade em português,
-- ID do SRM, Ação a ser tomada e Link do DCCS; Risco-DRMS: comentário da validação do DRMS existente.
-- Pré-requisitos: Scripts/HUB/01.
-- Idempotente. Nível de compatibilidade 120. Não altera dados. Rollback: MUD-114_rollback_campos_rodada_12_11.sql.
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

IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusTextoIndependencia') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusTextoIndependencia] NVARCHAR(500) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusTextoRisco') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusTextoRisco] NVARCHAR(500) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusTextoOrcamento') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusTextoOrcamento] NVARCHAR(500) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'DescricaoOportunidadePt') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [DescricaoOportunidadePt] NVARCHAR(2000) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'IdSrm') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [IdSrm] NVARCHAR(100) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'AcaoASerTomada') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [AcaoASerTomada] NVARCHAR(500) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'LinkDccs') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [LinkDccs] NVARCHAR(1000) NULL;
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ComentarioValidacaoDrms') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [ComentarioValidacaoDrms] NVARCHAR(500) NULL;

COMMIT TRANSACTION;
GO

-- Conferência: 8 linhas ok.
SELECT N'StatusTextoIndependencia' AS Item, CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'StatusTextoIndependencia') IS NULL THEN N'FALTA' ELSE N'ok' END AS Situacao
UNION ALL SELECT N'StatusTextoRisco', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'StatusTextoRisco') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'StatusTextoOrcamento', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'StatusTextoOrcamento') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'DescricaoOportunidadePt', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'DescricaoOportunidadePt') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'IdSrm', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'IdSrm') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'AcaoASerTomada', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'AcaoASerTomada') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'LinkDccs', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'LinkDccs') IS NULL THEN N'FALTA' ELSE N'ok' END
UNION ALL SELECT N'ComentarioValidacaoDrms', CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'ComentarioValidacaoDrms') IS NULL THEN N'FALTA' ELSE N'ok' END;
GO

SET NOEXEC OFF;
GO
