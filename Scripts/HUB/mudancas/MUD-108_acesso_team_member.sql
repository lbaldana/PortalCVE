SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-108: membro ativo do Team Member passa a ver a solicitação
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-108_acesso_team_member.sql
-- Pré-requisitos: Scripts/HUB/02 e MUD-101.
-- Altera HUB.fn_GetOpportunitiesByUserAccess só para ACRESCENTAR (OR) o membro ativo; a regra dos projetos continua igual.
-- Não altera dados. Idempotente. Nível de compatibilidade 120. Rollback: MUD-108_rollback_acesso_team_member.sql (devolve a função do script 02).
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess') IS NULL OR OBJECT_ID(N'HUB.HUBOpportunityTeamMember', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.fn_GetOpportunitiesByUserAccess ou HUB.HUBOpportunityTeamMember. Rode antes o Scripts/HUB/02 e a MUD-101. Nada foi alterado.', 16, 1);
    SET NOEXEC ON;
END
GO

IF OBJECT_DEFINITION(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess')) NOT LIKE N'%HUBOpportunityTeamMember%'
BEGIN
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
    WHERE
    (
        EXISTS
        (
            SELECT 1
            FROM UsuariosRelacionados U
            WHERE U.UserEmail = O.CriadoPorEmail
        )
        OR EXISTS
        (
            SELECT 1
            FROM HUB.HUBOpportunityTeamMember T
            WHERE T.HUBOpportunityId = O.Id
              AND T.Ativo = 1
              AND T.UsuarioEmail = @Usuario
        )
    )
    AND ISNULL(O.ExclusaoLogica, 0) = 0
);');
    PRINT N'MUD-108: função alterada.';
END
ELSE
    PRINT N'MUD-108: função já considera o Team Member.';
GO

-- Conferência: 1 linha com Situacao = ok.
SELECT N'HUB.fn_GetOpportunitiesByUserAccess' AS Item,
       CASE WHEN OBJECT_DEFINITION(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess')) LIKE N'%HUBOpportunityTeamMember%' THEN N'ok' ELSE N'FALTA' END AS Situacao;
GO

SET NOEXEC OFF;
GO
