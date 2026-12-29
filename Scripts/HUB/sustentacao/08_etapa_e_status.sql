SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Sustentação 08: etapa atual e status das etapas de uma solicitação (SOMENTE LEITURA)
   Uso: informar @Id e rodar tudo (F5). Mesma regra da listagem do portal (matriz de aplicabilidade de 11/11 e 16/11):
     - DRMS existente = Sim com Validação do HUB diferente de Reprovado: KYC-BCK, Independência e Riscos não aplicáveis (16/11).
       Exceção (12/11): tipos Aditivo e Engagement filho mantêm as três.
     - Reavaliação do DRMS com Abertura de novo engagement = Não: KYC-BCK, Independência e Orçamento não aplicáveis.
     - Reavaliação do DRMS sem resposta Sim na Abertura: Orçamento não aplicável.
     - Client retention: Independência e Orçamento não aplicáveis.
     - DRMS existente sem a Validação do HUB (Aprovado, Vinculado antigo ou Reprovado): a etapa fica em Riscos, mesmo não aplicável.
     - etapa atual = primeira etapa aplicável com algum status diferente de Finalizado e N/A (vazio conta como pendente);
       rascunho sem nenhum status preenchido: Dados para Oportunidade.
     - Dados para Oportunidade concluída quando a solicitação saiu de rascunho (StatusSolicitacao diferente de 1).
   Resultados: 1. status gravados; 2. situação de cada etapa, com a etapa atual na última linha.
   ===================================================================================== */
SET NOCOUNT ON;
DECLARE @Id BIGINT = 0;   -- <<< Id da solicitação (número da tela, sem o #)

IF NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunities] WHERE Id = @Id)
BEGIN
    SELECT N'Solicitação não encontrada' AS Resultado, @Id AS Id;
    RETURN;
END

/* 1. Status gravados */
SELECT o.Id, o.StatusSolicitacao, o.ExclusaoLogica, o.TipoRequisicao, o.AberturaNovoEngagement, o.UtilizarDrmsExistente, o.ValidacaoDrmsHub,
       o.StatusBck, o.StatusDesc, o.StatusSrm, o.StatusDccs, o.StatusPmr, o.StatusDrms, o.StatusProposta, o.StatusPaf, o.StatusEngagement
FROM [HUB].[HUBOpportunities] o WHERE o.Id = @Id;

/* 2. Situação de cada etapa e 3. etapa atual */
;WITH b AS (
    SELECT o.*,
           CASE WHEN LTRIM(RTRIM(ISNULL(o.UtilizarDrmsExistente, N''))) = N'Sim' AND LTRIM(RTRIM(ISNULL(o.ValidacaoDrmsHub, N''))) <> N'Reprovado'
                     AND LTRIM(RTRIM(ISNULL(o.TipoRequisicao, N''))) COLLATE Latin1_General_CS_AS NOT IN (N'Aditivo', N'Engagement filho') THEN 1 ELSE 0 END AS DrmsDesliga,
           CASE WHEN LTRIM(RTRIM(ISNULL(o.UtilizarDrmsExistente, N''))) = N'Sim'
                     AND LTRIM(RTRIM(ISNULL(o.ValidacaoDrmsHub, N''))) NOT IN (N'Vinculado', N'Aprovado', N'Reprovado') THEN 1 ELSE 0 END AS AguardaVinculo,
           CASE WHEN LTRIM(RTRIM(ISNULL(o.TipoRequisicao, N''))) COLLATE Latin1_General_CS_AS = N'Client retention' THEN 1 ELSE 0 END AS ClientRetention,
           CASE WHEN LTRIM(RTRIM(ISNULL(o.TipoRequisicao, N''))) COLLATE Latin1_General_CS_AS = N'Reavaliação do DRMS' THEN 1 ELSE 0 END AS Reavaliacao,
           CASE WHEN LTRIM(RTRIM(ISNULL(o.AberturaNovoEngagement, N''))) = N'Não' THEN 1 ELSE 0 END AS AberturaNao,
           CASE WHEN LTRIM(RTRIM(ISNULL(o.AberturaNovoEngagement, N''))) = N'Sim' THEN 1 ELSE 0 END AS AberturaSim
    FROM [HUB].[HUBOpportunities] o WHERE o.Id = @Id),
s AS (
    SELECT 1 AS Ordem, N'KYC-BCK' AS Etapa, StatusSolicitacao,
           CASE WHEN DrmsDesliga = 1 OR (Reavaliacao = 1 AND AberturaNao = 1) THEN 0 ELSE 1 END AS Aplicavel, 0 AS Trava,
           StatusBck AS S1, CAST(NULL AS NVARCHAR(255)) AS S2, CAST(NULL AS NVARCHAR(255)) AS S3, 1 AS Qtd FROM b
    UNION ALL SELECT 2, N'Independência', StatusSolicitacao,
           CASE WHEN DrmsDesliga = 1 OR ClientRetention = 1 OR (Reavaliacao = 1 AND AberturaNao = 1) THEN 0 ELSE 1 END, 0,
           StatusDesc, StatusSrm, StatusDccs, 3 FROM b
    UNION ALL SELECT 3, N'Riscos', StatusSolicitacao, CASE WHEN DrmsDesliga = 1 THEN 0 ELSE 1 END, AguardaVinculo, StatusPmr, StatusDrms, NULL, 2 FROM b
    UNION ALL SELECT 4, N'Orçamento', StatusSolicitacao,
           CASE WHEN ClientRetention = 1 OR (Reavaliacao = 1 AND AberturaSim = 0) THEN 0 ELSE 1 END, 0,
           StatusProposta, StatusPaf, StatusEngagement, 3 FROM b),
c AS (
    SELECT Ordem, Etapa, StatusSolicitacao, Aplicavel, Trava, S1, S2, S3, Qtd,
           (CASE WHEN S1 IN (N'Finalizado', N'N/A') THEN 1 ELSE 0 END + CASE WHEN Qtd >= 2 AND S2 IN (N'Finalizado', N'N/A') THEN 1 ELSE 0 END
            + CASE WHEN Qtd = 3 AND S3 IN (N'Finalizado', N'N/A') THEN 1 ELSE 0 END) AS Concluidos,
           (CASE WHEN NULLIF(LTRIM(RTRIM(S1)), N'') IS NULL THEN 0 ELSE 1 END + CASE WHEN Qtd >= 2 AND NULLIF(LTRIM(RTRIM(S2)), N'') IS NOT NULL THEN 1 ELSE 0 END
            + CASE WHEN Qtd = 3 AND NULLIF(LTRIM(RTRIM(S3)), N'') IS NOT NULL THEN 1 ELSE 0 END) AS Preenchidos
    FROM s),
d AS (
    SELECT c.*,
           CASE WHEN Aplicavel = 0 AND Trava = 1 THEN N'Aguardando a validação do HUB'
                WHEN Aplicavel = 0 THEN N'Não aplicável'
                WHEN Concluidos = Qtd AND Trava = 0 THEN N'Concluída'
                WHEN Concluidos = Qtd THEN N'Aguardando a validação do HUB'
                WHEN Preenchidos = 0 THEN N'Não iniciado'
                ELSE N'Em andamento' END AS Situacao,
           CASE WHEN (Aplicavel = 1 AND Concluidos < Qtd) OR Trava = 1 THEN 1 ELSE 0 END AS Pendente
    FROM c)
SELECT 0 AS Ordem, N'Dados para Oportunidade' AS Etapa,
       CASE WHEN StatusSolicitacao <> 1 THEN N'Concluída' ELSE N'Em andamento' END AS Situacao,
       CASE WHEN StatusSolicitacao <> 1 THEN N'Submetida' ELSE N'Rascunho' END AS Detalhe
FROM b
UNION ALL
SELECT Ordem, Etapa, Situacao,
       ISNULL(S1, N'-') + ISNULL(N' | ' + S2, CASE WHEN Qtd >= 2 THEN N' | -' ELSE N'' END) + ISNULL(N' | ' + S3, CASE WHEN Qtd = 3 THEN N' | -' ELSE N'' END)
FROM d
UNION ALL
SELECT 9, N'>> Etapa atual',
       CASE WHEN o.StatusSolicitacao = 1 AND COALESCE(o.StatusBck, o.StatusDesc, o.StatusSrm, o.StatusDccs, o.StatusPmr, o.StatusDrms, o.StatusProposta, o.StatusPaf, o.StatusEngagement) IS NULL
                 THEN N'Dados para Oportunidade'
            ELSE ISNULL((SELECT TOP 1 d.Etapa FROM d WHERE d.Pendente = 1 ORDER BY d.Ordem), N'Concluída') END,
       N''
FROM b o
ORDER BY Ordem;
