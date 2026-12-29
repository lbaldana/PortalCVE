SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Sustentação 14: visão da Central de Cadastro e do Administrador (SOMENTE LEITURA)
   Uso: informar @Email (o e-mail do login) no início do segundo bloco e rodar tudo (F5). Não grava nada no banco.
   Nível de compatibilidade 120.
   Regra da solicitação (a de 02_por_que_usuario_nao_ve.sql): o usuário vê a solicitação não excluída que criou, a de que é
   Responsável Hub, a em que é Team Member ativo e a criada por alguém de um projeto em comum (Opportunity.OpportunitySecurityAccess).
   Visão total (correção de 05/12): quem entra no portal com o perfil Central de Cadastro (3) ou Administrador (1), e tem esse perfil
   no cadastro (Identity.UserSystemProfile), vê todas as solicitações não excluídas. Antes da correção, a Central e o Administrador
   seguiam a regra da solicitação: este script mede quantas ficam de fora para o usuário.
   Resultados:
     1. Perfis do ambiente: a API conta como HUB os Ids 1 e 3; os nomes precisam ser Administrador e Central de Cadastro.
     2. O usuário e os perfis dele (com mais de um, o login pergunta qual usar; só Central ou Administrador dão a visão total).
     3. Números: solicitações não excluídas, quantas ele vê pela regra da solicitação e quantas não vê.
     4. Por que vê (criador, Responsável Hub, Team Member, projeto em comum).
     5. As 20 mais recentes que ele não vê pela regra da solicitação (na ordem da lista do HUB).
     6. Conclusão.
   Relacionados: 02_por_que_usuario_nao_ve.sql (uma solicitação) e 10_perfil_hub_do_usuario.sql (perfil HUB do usuário).
   ===================================================================================== */
SET NOCOUNT ON;
IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.HUBOpportunityTeamMember', N'U') IS NULL
   OR COL_LENGTH(N'HUB.HUBOpportunities', N'AnalistaAtendimentoEmail') IS NULL OR OBJECT_ID(N'Opportunity.OpportunitySecurityAccess', N'U') IS NULL
BEGIN
    RAISERROR(N'Este banco não tem o HUB 2.0.0 completo (scripts 01 a 57). Use 02_por_que_usuario_nao_ve.sql.', 16, 1);
    SET NOEXEC ON;
END
GO

SET NOCOUNT ON;
DECLARE @Email NVARCHAR(255) = N'informe.o.email@empresa.com';   -- <<< e-mail do usuário
SET @Email = LTRIM(RTRIM(@Email));

DECLARE @UserId INT = (SELECT TOP (1) UserID FROM [Identity].[User] WHERE Email = @Email ORDER BY UserID);
DECLARE @QtdePerfis INT = (SELECT COUNT(*) FROM [Identity].[UserSystemProfile] WHERE UserId = @UserId);
DECLARE @TemHub BIT = CASE WHEN EXISTS (SELECT 1 FROM [Identity].[UserSystemProfile] WHERE UserId = @UserId AND SystemProfileId IN (1, 3)) THEN 1 ELSE 0 END;

/* 1. Perfis do ambiente */
SELECT s.Id, s.[Name] AS Perfil,
       CASE WHEN s.Id IN (1, 3) THEN N'Sim' ELSE N'Não' END AS ContaComoHubNaApi,
       CASE WHEN s.Id = 1 AND s.[Name] <> N'Administrador' THEN N'ATENÇÃO: a API espera Administrador no Id 1'
            WHEN s.Id = 3 AND s.[Name] <> N'Central de Cadastro' THEN N'ATENÇÃO: a API espera Central de Cadastro no Id 3'
            ELSE N'' END AS Conferencia
FROM [Identity].[SystemProfile] s
ORDER BY s.Id;

/* 2. O usuário e os perfis dele */
SELECT u.UserID, u.Email, u.[Name], u.IsActive, @QtdePerfis AS QtdePerfis
FROM [Identity].[User] u
WHERE u.UserID = @UserId;

SELECT p.SystemProfileId, s.[Name] AS Perfil,
       CASE WHEN p.SystemProfileId IN (1, 3) THEN N'Sim (entrando com este perfil)' ELSE N'Não' END AS DaVisaoTotal
FROM [Identity].[UserSystemProfile] p
LEFT JOIN [Identity].[SystemProfile] s ON s.Id = p.SystemProfileId
WHERE p.UserId = @UserId
ORDER BY p.SystemProfileId;

/* Regra da solicitação, como a API calcula para os perfis sem a visão total */
IF OBJECT_ID(N'tempdb..#Colegas') IS NOT NULL DROP TABLE #Colegas;
SELECT DISTINCT a.UserEmail
INTO #Colegas
FROM Opportunity.OpportunitySecurityAccess a
WHERE a.UserEmail IS NOT NULL
  AND a.ServiceProjectName IN (SELECT ServiceProjectName FROM Opportunity.OpportunitySecurityAccess
                               WHERE (UserName = @Email OR UserEmail = @Email) AND ServiceProjectName IS NOT NULL);

IF OBJECT_ID(N'tempdb..#Sol') IS NOT NULL DROP TABLE #Sol;
SELECT o.Id, o.StatusSolicitacao, o.CriadoPorEmail, o.CreatedDate, o.ModifiedDate, o.DataSubmissao, o.StatusAtendimento,
       o.AnalistaAtendimentoEmail, o.TipoRequisicao, o.TituloOportunidade, o.Cliente,
       CASE WHEN o.CriadoPorEmail = @Email THEN N'criador'
            WHEN o.AnalistaAtendimentoEmail = @Email THEN N'Responsável Hub'
            WHEN EXISTS (SELECT 1 FROM HUB.HUBOpportunityTeamMember m WHERE m.HUBOpportunityId = o.Id AND m.Ativo = 1 AND m.UsuarioEmail = @Email)
              THEN N'Team Member'
            WHEN EXISTS (SELECT 1 FROM #Colegas c WHERE c.UserEmail = o.CriadoPorEmail) THEN N'projeto em comum'
       END AS Motivo
INTO #Sol
FROM HUB.HUBOpportunities o
WHERE ISNULL(o.ExclusaoLogica, 0) = 0;

DECLARE @Total INT, @Rascunhos INT, @Submetidas INT, @Ve INT, @NaoVe INT, @NaoVeSubmetidas INT, @NaoVe7Dias INT;
SELECT @Total = COUNT(*),
       @Rascunhos = SUM(CASE WHEN StatusSolicitacao = 1 THEN 1 ELSE 0 END),
       @Submetidas = SUM(CASE WHEN StatusSolicitacao = 2 THEN 1 ELSE 0 END),
       @Ve = SUM(CASE WHEN Motivo IS NOT NULL THEN 1 ELSE 0 END),
       @NaoVe = SUM(CASE WHEN Motivo IS NULL THEN 1 ELSE 0 END),
       @NaoVeSubmetidas = SUM(CASE WHEN Motivo IS NULL AND StatusSolicitacao = 2 THEN 1 ELSE 0 END),
       @NaoVe7Dias = SUM(CASE WHEN Motivo IS NULL AND StatusSolicitacao = 2 AND DataSubmissao >= DATEADD(DAY, -7, GETUTCDATE()) THEN 1 ELSE 0 END)
FROM #Sol;

/* 3. Números */
SELECT @Total AS NaoExcluidas, ISNULL(@Rascunhos, 0) AS Rascunhos, ISNULL(@Submetidas, 0) AS Submetidas,
       ISNULL(@Ve, 0) AS VePelaRegraDaSolicitacao, ISNULL(@NaoVe, 0) AS NaoVePelaRegraDaSolicitacao,
       ISNULL(@NaoVeSubmetidas, 0) AS SubmetidasQueNaoVe, ISNULL(@NaoVe7Dias, 0) AS SubmetidasNos7DiasQueNaoVe,
       CASE WHEN @TemHub = 1 THEN @Total ELSE ISNULL(@Ve, 0) END AS VeComAVisaoTotal;

/* 4. Por que vê */
SELECT ISNULL(Motivo, N'(não vê)') AS Motivo, COUNT(*) AS Solicitacoes
FROM #Sol
GROUP BY ISNULL(Motivo, N'(não vê)')
ORDER BY COUNT(*) DESC;

/* 5. As 20 mais recentes que ele não vê pela regra da solicitação */
SELECT TOP (20) s.Id,
       CASE s.StatusSolicitacao WHEN 1 THEN N'Rascunho' WHEN 2 THEN N'Submetida' ELSE CAST(s.StatusSolicitacao AS NVARCHAR(10)) END AS Situacao,
       s.CriadoPorEmail AS Criador, s.CreatedDate AS CriadaEm, s.DataSubmissao AS SubmetidaEm, s.StatusAtendimento,
       s.AnalistaAtendimentoEmail AS ResponsavelHub, s.TipoRequisicao, LEFT(s.TituloOportunidade, 80) AS Titulo, LEFT(s.Cliente, 60) AS Cliente
FROM #Sol s
WHERE s.Motivo IS NULL
ORDER BY ISNULL(s.ModifiedDate, s.CreatedDate) DESC, s.Id DESC;

/* 6. Conclusão */
SELECT CASE
         WHEN @UserId IS NULL THEN N'Usuário não está no cadastro: não entra no portal.'
         WHEN @TemHub = 0 THEN N'Sem Central de Cadastro nem Administrador no cadastro: a correção não muda o que ele vê (regra da solicitação).'
         WHEN ISNULL(@NaoVe, 0) = 0 THEN N'Pela regra da solicitação ele já vê todas as solicitações não excluídas.'
         ELSE CONCAT(N'Pela regra da solicitação (produção até a correção) ele não vê ', @NaoVe, N' de ', @Total, N' solicitações (',
                     ISNULL(@NaoVeSubmetidas, 0), N' submetidas). Com a correção, entrando como Central de Cadastro ou Administrador, vê todas.')
       END AS Conclusao,
       CASE
         WHEN @UserId IS NULL OR @TemHub = 0 THEN N''
         WHEN @QtdePerfis > 1 THEN N'Tem mais de um perfil: no login, escolher Central de Cadastro ou Administrador (o selo ao lado do nome mostra o perfil). Entrando como Executivo, vale a regra da solicitação.'
         ELSE N'Tem um perfil só: o login entra direto com ele.'
       END AS Login;

DROP TABLE #Sol;
DROP TABLE #Colegas;
GO
SET NOEXEC OFF;
GO
