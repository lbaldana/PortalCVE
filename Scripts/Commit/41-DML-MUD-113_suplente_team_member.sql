SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - MUD-113: Gerente Suplente passa a ser Team Member (o campo saiu da tela; a coluna fica)
-- Pasta no pacote: Scripts/HUB/mudancas/MUD-113_suplente_team_member.sql
-- Pré-requisitos: Scripts/HUB/01, MUD-101 (Team Member) e MUD-108 (acesso pelo Team Member).
-- Idempotente. Nível de compatibilidade 120. ALTERA DADOS: inclui cada Gerente Suplente como Team Member ativo, Read/Write,
-- papel Pursuit Support, marcado com CriadoPorEmail = MUD-113. Não duplica quem já é membro (ativo ou não) e não apaga a coluna.
-- O Gerente Suplente gravado como nome vira membro quando o nome é de um único usuário do portal.
-- Rollback: MUD-113_rollback_suplente_team_member.sql (apaga só os membros com a marca MUD-113).
-- =====================================================================================
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunityTeamMember', N'U') IS NULL OR OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunityTeamMember ou HUB.fn_GetOpportunitiesByUserAccess. Rode antes a MUD-101 e a MUD-108. Nada foi gravado.', 16, 1);
    SET NOEXEC ON;
END
GO

IF OBJECT_ID(N'tempdb..#Suplente') IS NOT NULL DROP TABLE #Suplente;
CREATE TABLE #Suplente ([OportunidadeId] BIGINT NOT NULL, [Valor] NVARCHAR(255) NOT NULL, [Email] NVARCHAR(256) NULL, [Nome] NVARCHAR(256) NULL,
    [Situacao] NVARCHAR(40) NULL, [AcessoAntes] INT NULL, [AcessoDepois] INT NULL);

INSERT INTO #Suplente ([OportunidadeId], [Valor], [Email], [Nome])
SELECT o.[Id], LTRIM(RTRIM(o.[GerenteSuplente])),
       COALESCE(pe.[Email], pn.[Email], CASE WHEN CHARINDEX(N'@', o.[GerenteSuplente]) > 0 THEN LTRIM(RTRIM(o.[GerenteSuplente])) END),
       COALESCE(pe.[Name], pn.[Name])
FROM [HUB].[HUBOpportunities] o
OUTER APPLY (SELECT TOP 1 u.[Email], u.[Name] FROM [Identity].[User] u WHERE u.[Email] = LTRIM(RTRIM(o.[GerenteSuplente]))) pe
OUTER APPLY (SELECT MIN(u.[Email]) AS [Email], MIN(u.[Name]) AS [Name] FROM [Identity].[User] u
             WHERE pe.[Email] IS NULL AND u.[Name] = LTRIM(RTRIM(o.[GerenteSuplente])) HAVING COUNT(*) = 1) pn
WHERE o.[ExclusaoLogica] = 0 AND NULLIF(LTRIM(RTRIM(o.[GerenteSuplente])), N'') IS NOT NULL;

UPDATE s SET [Situacao] = CASE
        WHEN s.[Email] IS NULL THEN N'sem usuário no portal'
        WHEN EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityTeamMember] m WHERE m.[HUBOpportunityId] = s.[OportunidadeId] AND m.[UsuarioEmail] = s.[Email] AND m.[CriadoPorEmail] = N'MUD-113') THEN N'já migrado'
        WHEN EXISTS (SELECT 1 FROM [HUB].[HUBOpportunityTeamMember] m WHERE m.[HUBOpportunityId] = s.[OportunidadeId] AND m.[UsuarioEmail] = s.[Email]) THEN N'já era membro'
        ELSE N'migrar' END
FROM #Suplente s;

-- Acesso antes (função de acesso da listagem), por suplente a migrar
UPDATE s SET [AcessoAntes] = (SELECT COUNT(*) FROM [HUB].[fn_GetOpportunitiesByUserAccess](s.[Email]) f WHERE f.[Id] = s.[OportunidadeId])
FROM #Suplente s WHERE s.[Email] IS NOT NULL;
GO

BEGIN TRANSACTION;

INSERT INTO [HUB].[HUBOpportunityTeamMember] ([HUBOpportunityId], [UsuarioEmail], [UsuarioNome], [PapelOportunidade], [AcessoOportunidade], [TeamAdmin], [Ativo], [CriadoPorEmail], [DataCriacao])
SELECT s.[OportunidadeId], s.[Email], s.[Nome], N'Pursuit Support', N'Read/Write', 0, 1, N'MUD-113', SYSUTCDATETIME()
FROM #Suplente s WHERE s.[Situacao] = N'migrar';
PRINT N'MUD-113: Gerentes Suplentes incluídos como Team Member: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

COMMIT TRANSACTION;
GO

UPDATE s SET [AcessoDepois] = (SELECT COUNT(*) FROM [HUB].[fn_GetOpportunitiesByUserAccess](s.[Email]) f WHERE f.[Id] = s.[OportunidadeId])
FROM #Suplente s WHERE s.[Email] IS NOT NULL;

-- Conferência: PerdeuAcesso = 0. Cada linha mostra o suplente, a situação e o acesso à solicitação antes e depois (1 = vê).
SELECT [OportunidadeId], [Valor] AS GerenteSuplente, [Email], [Situacao], [AcessoAntes], [AcessoDepois] FROM #Suplente ORDER BY [OportunidadeId];
SELECT COUNT(*) AS PerdeuAcesso FROM #Suplente WHERE [AcessoDepois] < [AcessoAntes];
SELECT COUNT(*) AS MembrosMud113 FROM [HUB].[HUBOpportunityTeamMember] WHERE [CriadoPorEmail] = N'MUD-113';
DROP TABLE #Suplente;
GO

SET NOEXEC OFF;
GO
