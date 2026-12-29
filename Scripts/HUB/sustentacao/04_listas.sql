SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Sustentação 04: listas suspensas da tela (SOMENTE LEITURA)
   Uso: informar @NomeInterno (o nome da lista; vazio = só os resumos) e rodar tudo (F5). Resultados:
     1. Opções da lista @NomeInterno, na ordem da tela, com a opção pai (listas em cascata).
     2. Listas em cascata com opção sem pai ou com pai que não existe na lista de cima.
     3. Listas da tela sem nenhuma opção (aparecem vazias).
   O NomeInterno de cada campo está no dicionário de campos (coluna "Lista (NomeInterno)"). No navegador, a chamada
   /FormularioSolicitacao/Opcoes?nomeInterno=<nome> mostra o mesmo conteúdo.
   ===================================================================================== */
SET NOCOUNT ON;
DECLARE @NomeInterno NVARCHAR(200) = N'';   -- <<< ex.: N'CurrencyIsoCode', N'gCRM_Function_Level_2__c', N'TipoRequisicao'

/* 1. Opções */
IF @NomeInterno <> N''
    SELECT Ordem, Opcao, OpcaoPai, Lista, Campo, ValorPadrao, Id
    FROM HUB.ERSOpcoesEscolha
    WHERE NomeInterno = @NomeInterno
    ORDER BY Ordem, Opcao;

/* 2. Cascatas: filho -> lista do pai */
DECLARE @Cascatas TABLE (Filho NVARCHAR(200), Pai NVARCHAR(200));
INSERT INTO @Cascatas VALUES (N'gCRM_Function_Level_2__c', N'gCRM_Client_Service_L1__c'),   -- Client Service Level 2 <- Level 1
                             (N'gCRM_Function_Level_3__c', N'gCRM_Function_Level_2__c'),    -- Client Service Level 3 <- Level 2
                             (N'gCRM_Engagement_Sector__c', N'gCRM_Engagement_Industry__c'); -- Engagement Sector <- Industry
SELECT c.Filho AS Lista, f.Opcao, f.OpcaoPai,
       CASE WHEN f.OpcaoPai IS NULL THEN 'sem OpcaoPai: nunca aparece na tela'
            WHEN c.Filho = N'gCRM_Function_Level_2__c' AND f.OpcaoPai = N'Internal Services'
                 THEN N'esperado: o Client Service Level 1 não tem a opção Internal Services'
            ELSE N'OpcaoPai não existe na lista de cima' END AS Situacao
FROM @Cascatas c
JOIN HUB.ERSOpcoesEscolha f ON f.NomeInterno = c.Filho
WHERE f.OpcaoPai IS NULL
   OR NOT EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha p WHERE p.NomeInterno = c.Pai AND p.Opcao = f.OpcaoPai)
ORDER BY c.Filho, f.Opcao;

/* 3. Listas da tela sem opções */
DECLARE @Listas TABLE (NomeInterno NVARCHAR(200) PRIMARY KEY);
INSERT INTO @Listas VALUES (N'Business'),(N'CidadedeEmissaodoFaturamento'),(N'CurrencyIsoCode'),(N'DeloitteparaoFaturamento'),(N'G2G_Incumbent'),
    (N'G2G_Status'),(N'G2G_YesNoNA'),(N'HaveraInteracaoEntidadeLocal'),(N'HonorariosContingentes'),(N'InvestorDevelopInnovationEngagement'),
    (N'NivelSuporte'),(N'OfferClassifiedAsNonTraditionalBM'),(N'Operate'),(N'OperateType'),(N'Oralliance'),(N'OutrasEmpresasEnvolvidas'),
    (N'OutrasServiceLines'),(N'PDD'),(N'PON'),(N'RiscoCliente'),(N'RiscoTrabalho'),(N'Riscofinal'),(N'ServiceClassifiedAsInnovation'),
    (N'StageName'),(N'StrategicGrowthOffering'),(N'TipoDocumento'),(N'TipoEngagement'),(N'TipoRequisicao'),(N'TipoTarget'),(N'Type'),
    (N'UtilizacaoTerceiros'),(N'gCRM_Are_Assets_Involved__c'),(N'gCRM_Are_Orals_Anticipated__c'),(N'gCRM_Are_There_Opportunity_Alliances__c'),
    (N'gCRM_Billing_Arrangement__c'),(N'gCRM_Client_Service_L1__c'),(N'gCRM_Country__c'),(N'gCRM_Engagement_Industry__c'),
    (N'gCRM_Engagement_Sector__c'),(N'gCRM_Function_Level_2__c'),(N'gCRM_Function_Level_3__c'),(N'gCRM_Is_this_a_Child_Framework_Agreement__c'),
    (N'gCRM_Is_this_a_Parent_Framework_Agreemen__c'),(N'gCRM_Office_Location__c'),(N'gCRM_Source_of_Opportunity__c'),
    (N'gCRM_Will_There_Be_An_RFP_Process__c');
SELECT l.NomeInterno AS ListaVazia,
       CASE WHEN l.NomeInterno = N'PON' THEN 'esperado: lista sem origem definida' ELSE 'carregar pelo 04_listas_HUB.sql' END AS Observacao
FROM @Listas l
WHERE NOT EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha o WHERE o.NomeInterno = l.NomeInterno)
ORDER BY l.NomeInterno;

/* Service Lines (Dados Gerais): contagem por nível */
SELECT (SELECT COUNT(*) FROM HUB.ServiceLineL3) AS ServiceLineL3, (SELECT COUNT(*) FROM HUB.ServiceLineL4) AS ServiceLineL4,
       (SELECT COUNT(*) FROM HUB.ServiceLineL5) AS ServiceLineL5;
