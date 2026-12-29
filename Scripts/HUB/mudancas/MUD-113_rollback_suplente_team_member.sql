SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-113 (rollback): apaga os Team Members incluídos pela MUD-113 (CriadoPorEmail = MUD-113), mesmo que o HUB
-- os tenha alterado depois. Membros incluídos pela tela ficam. A coluna Gerente Suplente não foi alterada pela MUD-113.
-- Só com a API e o portal da versão anterior. Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
IF OBJECT_ID(N'HUB.HUBOpportunityTeamMember', N'U') IS NOT NULL
    DELETE FROM [HUB].[HUBOpportunityTeamMember] WHERE [CriadoPorEmail] = N'MUD-113';
PRINT N'MUD-113 rollback: membros apagados: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));
COMMIT TRANSACTION;
GO

SET NOEXEC OFF;
GO
