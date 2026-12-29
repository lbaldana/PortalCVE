SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-109: KYC-BCK, campo Status (texto livre do HUB)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-109_kyc_status_texto.sql
-- Pré-requisitos: Scripts/HUB/01.
-- Idempotente. Nível de compatibilidade 120. Não altera dados. Rollback: MUD-109_rollback_kyc_status_texto.sql.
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

IF COL_LENGTH(N'HUB.HUBOpportunities', N'StatusTextoBck') IS NULL
    ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusTextoBck] NVARCHAR(500) NULL;

COMMIT TRANSACTION;
GO

-- Conferência: 1 linha ok.
SELECT N'StatusTextoBck' AS Item, CASE WHEN COL_LENGTH(N'HUB.HUBOpportunities', N'StatusTextoBck') IS NULL THEN N'FALTA' ELSE N'ok' END AS Situacao;
GO

SET NOEXEC OFF;
GO
