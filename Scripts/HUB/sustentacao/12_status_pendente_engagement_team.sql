SET NOEXEC OFF;
GO
-- =====================================================================================
-- HUB CVE - Sustentação 12: status "Pendente Engagement Team" e DCCS com o cliente no DESC (SOMENTE LEITURA)
-- Desde 26/11: a Central de Cadastro devolve a solicitação ao Executivo com o Status da solicitação "Pendente Engagement Team" (MUD-130,
-- última opção da lista); só a Central e o Administrador mudam o status. E, com "Cliente consta no DESC?" = Sim e "DCCS existente?" = Não,
-- com só "Nenhuma" as descrições PT e EN não são cobradas; com condição marcada, o Executivo edita Número, datas, Analista e Link do DCCS até a
-- Central finalizar o DCCS. Desde 27/11, Número, datas, Analista e as descrições PT e EN são obrigatórios no envio e para finalizar nesse
-- estado (o Link não). A grade 3 mostra os registros nesse estado ainda sem esses dados: o envio dos rascunhos passa a ser recusado até o
-- Executivo preencher. A grade 4 mostra as submetidas com "DCCS existente?" = Sim sem as descrições: a Central passa a exigi-las ao finalizar.
-- Uso: rodar tudo (F5). Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;
GO

IF OBJECT_ID(N'HUB.HUBOpportunities', N'U') IS NULL OR OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
BEGIN
    RAISERROR(N'Falta HUB.HUBOpportunities ou HUB.ERSOpcoesEscolha: o formulário não está neste banco.', 16, 1);
    SET NOEXEC ON;
END
GO

-- Grade 1: opções do Status da solicitação (esperado: 6, "Pendente Engagement Team" por último; sem ela, rodar o 57)
SELECT [Ordem], [Opcao] FROM HUB.ERSOpcoesEscolha WHERE [NomeInterno] = N'StatusAtendimento' ORDER BY [Ordem], [Id];
GO

-- Grade 2: solicitações devolvidas ao Engagement Team (rascunho ou submetida), da alteração mais recente para a mais antiga
SELECT o.Id,
       CASE o.StatusSolicitacao WHEN 1 THEN N'Rascunho' WHEN 2 THEN N'Submetida' ELSE CAST(o.StatusSolicitacao AS NVARCHAR(10)) END AS Situacao,
       o.StatusAtendimento, o.TituloOportunidade, o.CriadoPorEmail, o.AnalistaAtendimentoEmail AS ResponsavelHub, o.ModifiedDate
FROM HUB.HUBOpportunities o
WHERE o.ExclusaoLogica = 0 AND o.StatusAtendimento = N'Pendente Engagement Team'
ORDER BY o.ModifiedDate DESC;
GO

-- Grade 3: DCCS com o cliente no DESC e "DCCS existente?" = Não, por situação, condição e status do DCCS (rascunho com condição e dado vazio:
-- o envio cobra Número, datas, Analista e as descrições; submetida com condição e dado vazio: a finalização cobra). A contagem inclui rascunhos com a aba Independência não
-- aplicável (por exemplo, "Utilizar DRMS existente?" = Sim), que o envio não cobra
SELECT CASE o.StatusSolicitacao WHEN 1 THEN N'Rascunho' WHEN 2 THEN N'Submetida' ELSE CAST(o.StatusSolicitacao AS NVARCHAR(10)) END AS Situacao,
       CASE WHEN LTRIM(RTRIM(REPLACE(ISNULL(o.CondicoesIndependencia, N''), N';', N''))) = N'' THEN N'nada marcado'
            WHEN LTRIM(RTRIM(REPLACE(o.CondicoesIndependencia, N';', N''))) = N'Nenhuma das condições acima se aplica.' THEN N'só Nenhuma'
            ELSE N'com condição (Executivo informa os dados do DCCS)' END AS Condicoes,
       ISNULL(o.StatusDccs, N'(vazio)') AS StatusDccs,
       SUM(CASE WHEN o.NumeroDCCs IS NULL OR o.DataInicioDCCs IS NULL OR o.DataFimDCCs IS NULL OR ISNULL(o.AnalistaDCCs, N'') = N''
                     OR ISNULL(o.DescricaoOportunidadePt, N'') = N'' OR ISNULL(o.DescricaoOportunidadeIngles, N'') = N'' THEN 1 ELSE 0 END) AS ComDadoDoDccsVazio,
       COUNT(*) AS Quantidade
FROM HUB.HUBOpportunities o
WHERE o.ExclusaoLogica = 0 AND o.ClienteConstaDesc = 1 AND o.DccsExistente = N'Não'
GROUP BY o.StatusSolicitacao, CASE WHEN LTRIM(RTRIM(REPLACE(ISNULL(o.CondicoesIndependencia, N''), N';', N''))) = N'' THEN N'nada marcado'
              WHEN LTRIM(RTRIM(REPLACE(o.CondicoesIndependencia, N';', N''))) = N'Nenhuma das condições acima se aplica.' THEN N'só Nenhuma'
              ELSE N'com condição (Executivo informa os dados do DCCS)' END, ISNULL(o.StatusDccs, N'(vazio)')
ORDER BY 1, 2, 3;
GO

-- Grade 4 (27/11): submetidas com "DCCS existente?" = Sim, DCCS ainda não Finalizado nem N/A e alguma descrição PT ou EN vazia (a Central
-- passa a exigir as descrições para finalizar o DCCS)
SELECT o.Id, o.TituloOportunidade, o.CriadoPorEmail, ISNULL(o.StatusDccs, N'(vazio)') AS StatusDccs, o.ModifiedDate
FROM HUB.HUBOpportunities o
WHERE o.ExclusaoLogica = 0 AND o.StatusSolicitacao = 2 AND o.DccsExistente = N'Sim'
  AND ISNULL(o.StatusDccs, N'') NOT IN (N'Finalizado', N'N/A')
  AND (ISNULL(o.DescricaoOportunidadePt, N'') = N'' OR ISNULL(o.DescricaoOportunidadeIngles, N'') = N'')
ORDER BY o.ModifiedDate DESC;
GO

SET NOEXEC OFF;
GO
