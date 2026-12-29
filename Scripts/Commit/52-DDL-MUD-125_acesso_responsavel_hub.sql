SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-125: Responsável Hub passa a ver a solicitação (17/11)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-125_acesso_responsavel_hub.sql
-- Altera HUB.fn_GetOpportunitiesByUserAccess só para ACRESCENTAR (OR) o Responsável Hub da solicitação (AnalistaAtendimentoEmail), que tem
-- o acesso de um Team Member Read/Write, e o criador mesmo sem projeto em comum: a regra fica idêntica à da API. Projetos e Team Member
-- continuam iguais. Coluna vazia não dá acesso.
-- Pré-requisitos: Scripts/HUB/01 e 02, MUD-106 (coluna e índice do Responsável Hub) e MUD-108 (função com o Team Member).
-- Não altera dados. Idempotente. Nível de compatibilidade 120. Rollback: MUD-125_rollback_acesso_responsavel_hub.sql (devolve a função da
-- MUD-108); na ordem decrescente, o rollback do 52 vem antes do rollback do 36.
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess') IS NULL
   OR OBJECT_DEFINITION(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess')) NOT LIKE N'%HUBOpportunityTeamMember%'
   OR COL_LENGTH(N'HUB.HUBOpportunities', N'AnalistaAtendimentoEmail') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.fn_GetOpportunitiesByUserAccess com o Team Member (MUD-108) ou a coluna AnalistaAtendimentoEmail (MUD-106). Nada foi alterado.', 16, 1);
    SET NOEXEC ON;
END
GO

IF OBJECT_DEFINITION(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess')) NOT LIKE N'%AnalistaAtendimentoEmail%'
   OR OBJECT_DEFINITION(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess')) NOT LIKE N'%O.CriadoPorEmail = @Usuario%'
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
        OR O.CriadoPorEmail = @Usuario
        OR O.AnalistaAtendimentoEmail = @Usuario
    )
    AND ISNULL(O.ExclusaoLogica, 0) = 0
);');
    PRINT N'MUD-125: função alterada.';
END
ELSE
    PRINT N'MUD-125: função já considera o Responsável Hub e o criador.';
GO

-- Conferência: 1 linha com Situacao = ok.
SELECT N'HUB.fn_GetOpportunitiesByUserAccess com o Responsável Hub e o criador' AS Item,
       CASE WHEN OBJECT_DEFINITION(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess')) LIKE N'%AnalistaAtendimentoEmail%'
             AND OBJECT_DEFINITION(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess')) LIKE N'%O.CriadoPorEmail = @Usuario%'
             AND OBJECT_DEFINITION(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess')) LIKE N'%HUBOpportunityTeamMember%' THEN N'ok' ELSE N'FALTA' END AS Situacao;
GO

SET NOEXEC OFF;
GO
