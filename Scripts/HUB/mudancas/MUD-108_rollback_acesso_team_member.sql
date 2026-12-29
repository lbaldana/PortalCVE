SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-108 (rollback): devolve HUB.fn_GetOpportunitiesByUserAccess à definição do script 02 (sem o Team Member).
-- Idempotente. Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess') IS NOT NULL
   AND OBJECT_DEFINITION(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess')) LIKE N'%HUBOpportunityTeamMember%'
    EXEC (N'ALTER FUNCTION [HUB].[fn_GetOpportunitiesByUserAccess]
(
    @Usuario NVARCHAR(250) -- nome ou e-mail
)
RETURNS TABLE
AS
RETURN
(
    WITH ProjetosUsuario AS
    (
        SELECT DISTINCT ServiceProjectName
        FROM Opportunity.OpportunitySecurityAccess
        WHERE UserName = @Usuario
           OR UserEmail = @Usuario
    ),
    UsuariosRelacionados AS
    (
        SELECT DISTINCT UserEmail
        FROM Opportunity.OpportunitySecurityAccess
        WHERE ServiceProjectName IN
        (
            SELECT ServiceProjectName
            FROM ProjetosUsuario
        )
        AND UserEmail IS NOT NULL
    )
    SELECT O.*
    FROM HUB.HUBOpportunities O
    WHERE EXISTS
    (
        SELECT 1
        FROM UsuariosRelacionados U
        WHERE U.UserEmail = O.CriadoPorEmail
    )
    AND ISNULL(O.ExclusaoLogica, 0) = 0
);');
GO

SET NOEXEC OFF;
GO
