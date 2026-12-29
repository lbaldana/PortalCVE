SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Sustentação 01: tudo sobre uma solicitação (SOMENTE LEITURA)
   Uso: informar @Id e rodar tudo (F5). Resultados:
     1. A solicitação: status, exclusão lógica, criador, datas, valores principais.
     2. As splits (ordem, líder, valor, níveis de serviço) e a soma comparada com o total.
     3. Quem pode ver: o criador e os usuários dos mesmos projetos (mesma regra da API e da
        HUB.fn_GetOpportunitiesByUserAccess). Mostra no máximo @MaxUsuarios linhas.
     4. Team Members ativos: também veem (Read/Write edita como quem tem acesso; Read-Only só visualiza).
     5. Responsável Hub: também vê, com leitura e escrita (desde 17/11).
   Desde 05/12 a Central de Cadastro e o Administrador (perfil escolhido no login e presente no cadastro) veem todas as não
   excluídas, fora dessas listas: 14_visao_central_admin.sql.
   ===================================================================================== */
SET NOCOUNT ON;
DECLARE @Id          BIGINT = 0;     -- <<< Id da solicitação (o número que aparece na tela, sem o #)
DECLARE @MaxUsuarios INT    = 200;   -- <<< limite de linhas da lista de quem pode ver

IF NOT EXISTS (SELECT 1 FROM HUB.HUBOpportunities WHERE Id = @Id)
BEGIN
    SELECT N'Solicitação não encontrada' AS Resultado, @Id AS Id;
    RETURN;
END

/* 1. Solicitação */
SELECT o.Id, o.TituloOportunidade AS Titulo, o.Cliente, o.Business, o.TipoRequisicao,
       o.StatusSolicitacao,
       CASE o.StatusSolicitacao WHEN 1 THEN 'Rascunho' WHEN 2 THEN 'Submetida' WHEN 3 THEN N'Em validação'
            WHEN 4 THEN N'Criada na integração' WHEN 5 THEN N'Concluída' WHEN 6 THEN 'Cancelada' WHEN 7 THEN 'Rejeitada'
            ELSE 'Desconhecido' END AS Status,
       o.ExclusaoLogica,
       CASE WHEN o.StatusSolicitacao = 1 AND o.ExclusaoLogica = 0 THEN 'sim' ELSE N'não' END AS PodeEditar,
       CASE WHEN o.StatusSolicitacao = 2 AND o.ExclusaoLogica = 0 THEN 'sim' ELSE N'não' END AS PodeEditarAbas,
       o.CriadoPorEmail, o.ModificadoPorEmail, o.CreatedDate AS CriadaEmUtc, o.ModifiedDate AS AlteradaEmUtc,
       o.DataSubmissao AS SubmetidaEmUtc, o.ContractingCurrency AS Moeda, o.ExpectedAmountBRL AS Total,
       o.Stage, o.JupiterOpportunityId AS IdIntegracao
FROM HUB.HUBOpportunities o
WHERE o.Id = @Id;

/* 2. Splits e soma */
SELECT s.Ordem, s.Id AS SplitId, s.SplitLeaderNome, s.SplitLeaderEmail, s.SplitAmount, s.SplitPercentage,
       s.SplitGeography, s.ClientServiceLevel1, s.ClientServiceLevel2, s.ClientServiceLevel3, s.ContractingEntity,
       s.CreatedDate AS GravadaEmUtc
FROM HUB.HUBOpportunitySplit s
WHERE s.HUBOpportunityId = @Id
ORDER BY s.Ordem;

SELECT COUNT(s.Id) AS Splits, SUM(s.SplitAmount) AS SomaSplits, o.ExpectedAmountBRL AS Total,
       CASE WHEN COUNT(s.Id) = 0 THEN 'sem splits (o submit exige pelo menos uma)'
            WHEN o.ExpectedAmountBRL IS NULL THEN N'total não informado'
            WHEN SUM(s.SplitAmount) = o.ExpectedAmountBRL THEN 'soma confere'
            ELSE 'soma diferente do total (o submit recusa)' END AS Situacao
FROM HUB.HUBOpportunities o
LEFT JOIN HUB.HUBOpportunitySplit s ON s.HUBOpportunityId = o.Id
WHERE o.Id = @Id
GROUP BY o.ExpectedAmountBRL;

/* 3. Quem pode ver */
DECLARE @Criador NVARCHAR(255) = (SELECT CriadoPorEmail FROM HUB.HUBOpportunities WHERE Id = @Id);
IF (SELECT ExclusaoLogica FROM HUB.HUBOpportunities WHERE Id = @Id) = 1
    SELECT N'Excluída (exclusão lógica): ninguém vê na tela. Para desfazer: 06_restaurar_exclusao_logica.sql' AS QuemPodeVer;
ELSE IF @Criador IS NULL
    SELECT N'Sem criador (CriadoPorEmail vazio): ninguém vê na tela' AS QuemPodeVer;
ELSE IF OBJECT_ID('Opportunity.OpportunitySecurityAccess', 'U') IS NULL
    SELECT @Criador AS Usuario, 'criador' AS Motivo;
ELSE
BEGIN
    -- vê quem criou e quem aparece (por e-mail ou nome) num projeto em que o criador aparece por e-mail
    ;WITH ProjetosDoCriador AS (
        SELECT DISTINCT ServiceProjectName FROM Opportunity.OpportunitySecurityAccess
        WHERE UserEmail = @Criador AND ServiceProjectName IS NOT NULL),
    Usuarios AS (
        SELECT @Criador AS Usuario, CAST(N'criador' AS NVARCHAR(300)) AS Motivo
        UNION
        SELECT ISNULL(a.UserEmail, a.UserName), N'mesmo projeto: ' + a.ServiceProjectName
        FROM Opportunity.OpportunitySecurityAccess a
        JOIN ProjetosDoCriador p ON p.ServiceProjectName = a.ServiceProjectName
        WHERE ISNULL(a.UserEmail, a.UserName) <> @Criador)
    SELECT TOP (@MaxUsuarios) Usuario, Motivo FROM Usuarios ORDER BY CASE WHEN Motivo = N'criador' THEN 0 ELSE 1 END, Usuario, Motivo;

    DECLARE @ProjCriador INT = (SELECT COUNT(DISTINCT ServiceProjectName) FROM Opportunity.OpportunitySecurityAccess
                                WHERE UserEmail = @Criador AND ServiceProjectName IS NOT NULL);
    SELECT @ProjCriador AS ProjetosDoCriador,
           CASE WHEN @ProjCriador = 0 THEN N'O criador não está em nenhum projeto da tabela de acesso: só ele vê a solicitação'
                ELSE N'Vê quem estiver num desses projetos (por e-mail ou nome)' END AS Observacao;
END

/* 4. Team Members ativos (também veem a solicitação não excluída) */
IF OBJECT_ID(N'HUB.HUBOpportunityTeamMember', N'U') IS NOT NULL
    EXEC sp_executesql N'SELECT UsuarioEmail AS Usuario, N''Team Member '' + ISNULL(AcessoOportunidade, N''(acesso não informado)'') AS Motivo
        FROM HUB.HUBOpportunityTeamMember WHERE HUBOpportunityId = @Id AND Ativo = 1 ORDER BY UsuarioEmail;', N'@Id BIGINT', @Id;

/* 5. Responsável Hub (também vê a solicitação não excluída, com leitura e escrita) */
IF COL_LENGTH(N'HUB.HUBOpportunities', N'AnalistaAtendimentoEmail') IS NOT NULL
    EXEC sp_executesql N'SELECT AnalistaAtendimentoEmail AS Usuario, N''Responsável Hub (leitura e escrita)'' AS Motivo
        FROM HUB.HUBOpportunities WHERE Id = @Id AND AnalistaAtendimentoEmail IS NOT NULL AND ISNULL(ExclusaoLogica, 0) = 0;', N'@Id BIGINT', @Id;
