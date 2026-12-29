SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-103 (rollback): retira as opções das listas IMO_SGO e Tags. Sem opções, os campos voltam a texto livre.
-- Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] IN (N'IMO_SGO', N'Tags');
GO

SET NOEXEC OFF;
GO
