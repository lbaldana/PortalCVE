SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Sustentação 11: Engagement filho e Aditivo já gravados (SOMENTE LEITURA)
-- Desde 25/11: no Engagement filho e no Aditivo o Opportunity Type é Expand (travado na tela) e a Predecessor Opportunity passa a valer;
-- no Engagement filho a pergunta "A oportunidade já foi criada?" é opcional e só aparece se já estiver respondida Sim.
-- Efeito nas solicitações já gravadas (DEV e QA/HML; produção começa vazia):
--   rascunho: o próximo salvar grava Expand (fora do fluxo reduzido); a Predecessor Opportunity passa a ser cobrada no submit;
--   submetida: mantém o Opportunity Type gravado (a Central troca, se precisar; ao alterar a aba 1, os obrigatórios do submit valem);
--   filho com "já foi criada?" = Sim: continua no fluxo reduzido, com a pergunta visível.
-- Uso: rodar tudo (F5). Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities: o formulário não está neste banco.', 16, 1);
    SET NOEXEC ON;
END
GO

-- Grade 1: resumo por tipo, situação e Opportunity Type
SELECT o.TipoRequisicao,
       CASE o.StatusSolicitacao WHEN 1 THEN N'Rascunho' WHEN 2 THEN N'Submetida' ELSE CAST(o.StatusSolicitacao AS NVARCHAR(10)) END AS Situacao,
       ISNULL(o.OpportunityType, N'(vazio)') AS OpportunityType,
       SUM(CASE WHEN o.OportunidadeJaCriada = N'Sim' THEN 1 ELSE 0 END) AS ComJaCriadaSim,
       SUM(CASE WHEN o.OpportunityType IN (N'Renew', N'Expand') AND ISNULL(o.OportunidadePredecessora, N'') = N'' THEN 1 ELSE 0 END) AS SemPredecessora,
       COUNT(*) AS Quantidade
FROM HUB.HUBOpportunities o
WHERE o.ExclusaoLogica = 0 AND o.TipoRequisicao COLLATE Latin1_General_CS_AS IN (N'Engagement filho', N'Aditivo')   -- tipo exato, como a API
GROUP BY o.TipoRequisicao, o.StatusSolicitacao, o.OpportunityType
ORDER BY o.TipoRequisicao, o.StatusSolicitacao, OpportunityType;
GO

-- Grade 2: as que não estão com Expand ou estão com "já foi criada?" = Sim (o que muda ou fica como está, conforme o cabeçalho)
SELECT o.Id, o.TipoRequisicao,
       CASE o.StatusSolicitacao WHEN 1 THEN N'Rascunho' WHEN 2 THEN N'Submetida' ELSE CAST(o.StatusSolicitacao AS NVARCHAR(10)) END AS Situacao,
       o.OpportunityType, o.OportunidadePredecessora, o.OportunidadeJaCriada, o.JupiterOpportunityId, o.StatusCriacaoOportunidade,
       o.CriadoPorEmail, o.ModifiedDate
FROM HUB.HUBOpportunities o
WHERE o.ExclusaoLogica = 0 AND o.TipoRequisicao COLLATE Latin1_General_CS_AS IN (N'Engagement filho', N'Aditivo')
  AND (ISNULL(o.OpportunityType, N'') <> N'Expand' OR o.OportunidadeJaCriada = N'Sim')
ORDER BY o.TipoRequisicao, o.Id;
GO

SET NOEXEC OFF;
GO
