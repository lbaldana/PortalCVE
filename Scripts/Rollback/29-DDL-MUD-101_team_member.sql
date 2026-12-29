SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-101 (rollback): retira a tabela de Team Member e as duas listas. Apaga os membros registrados.
-- Só com a API e o portal da versão anterior. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF OBJECT_ID(N'HUB.HUBOpportunityTeamMember', N'U') IS NOT NULL
    DROP TABLE [HUB].[HUBOpportunityTeamMember];
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    DELETE FROM [HUB].[ERSOpcoesEscolha] WHERE [NomeInterno] IN (N'TeamMemberPapelOportunidade', N'TeamMemberPapelSalesCredit');
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
