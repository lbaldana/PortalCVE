SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Pacote de banco para ambiente sem o HUB
   02 - Função HUB.fn_GetOpportunitiesByUserAccess: solicitações que um usuário pode ver (as dos usuários dos
        mesmos projetos, pela tabela Opportunity.OpportunitySecurityAccess). Idempotente: só cria se não existir.
   - A API aplica a mesma regra direto na consulta; a função continua disponível para conferência (bloco 16 do
     diagnóstico) e para outros consumidores.
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('HUB.HUBOpportunities', 'U') IS NULL
    RAISERROR('HUB.HUBOpportunities não existe. Rode o 01 primeiro.', 16, 1);
ELSE IF OBJECT_ID('Opportunity.OpportunitySecurityAccess', 'U') IS NULL
    RAISERROR('Opportunity.OpportunitySecurityAccess não existe neste banco: a função não foi criada.', 16, 1);
ELSE IF OBJECT_ID('HUB.fn_GetOpportunitiesByUserAccess') IS NULL
    EXEC (N'CREATE FUNCTION [HUB].[fn_GetOpportunitiesByUserAccess]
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

/* Conferência: uma linha com a função */
SELECT SCHEMA_NAME(schema_id) + N'.' + name AS Funcao, type_desc AS Tipo
FROM sys.objects WHERE object_id = OBJECT_ID('HUB.fn_GetOpportunitiesByUserAccess');
GO
