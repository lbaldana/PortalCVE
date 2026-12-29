SET NOEXEC OFF;
GO
/* =====================================================================================
   MUD-40 - Conferência das listas da tela por ambiente (SOMENTE LEITURA no banco do HUB)
   Rodar no DEV e no ambiente novo, com o resultado em grade, e comparar os resultados 2, 3 e 4 linha a linha.
   - Não altera nenhuma tabela: só lê HUB.ERSOpcoesEscolha e HUB.ServiceLineL3/L4/L5 (tabela temporária e variáveis de sessão).
   - Nível 120: sem STRING_AGG, OPENJSON, STRING_SPLIT, TRIM. OpcaoPai lida por SQL dinâmico (roda sem a coluna; o resultado 1 avisa).
   - @TelaComTaxonomia (início do bloco 2): 0 = tela com Client Service Level 1 a 3 nas listas gCRM_* (antes da MUD-04);
     1 = tela com as listas da taxonomia FY27 (depois da MUD-04). Muda só as colunas NaTela e a situação.
   Resultados:
     1. Ambiente: servidor, banco, nível, collation, colunas e índices das tabelas de lista; cópia antiga da taxonomia.
     2. Por lista (NomeInterno): opções, distintas, duplicadas, cascata, espaços e caracteres invisíveis, assinatura e
        situação contra o esperado. "2 Cascata": cada opção cujo pai não existe na lista do campo pai (não aparece na tela).
     3. Service Lines por nível. 4. Service Line L4 por L3.
   Texto: EspacoPontas = espaço, TAB ou quebra de linha no início ou fim (DATALENGTH, porque o = do SQL Server ignora
     espaço no fim); EspacoDuploInterno = dois espaços seguidos no meio; CaractereInvisivel = NCHAR(160), NCHAR(8203),
     NCHAR(65279), TAB ou quebra de linha em qualquer posição. Nas listas da taxonomia o esperado é o da fonte
     (EspacoDuploEsperado e InvisivelEsperado).
   Assinatura = CHECKSUM_AGG(BINARY_CHECKSUM(...)): diferencia maiúscula, acento e espaço. Igual nos dois ambientes =
     mesmos textos (com chance muito pequena de colisão).
   Esperado: contagem dos scripts de carga (integração, Get to Green, Business, taxonomia FY27) ou, nas listas do HUB, a
     contagem do DEV de 01/11 (nome antigo do enum). Service Lines: sem contagem de referência (comparar com o DEV).
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET TRANSACTION ISOLATION LEVEL READ COMMITTED;

IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NULL
BEGIN
    RAISERROR(N'HUB.ERSOpcoesEscolha não existe neste banco.', 16, 1);
    SET NOEXEC ON;
END
GO

/* ---------- 1. Ambiente ---------- */
SELECT N'1 Ambiente' AS Bloco, @@SERVERNAME AS Servidor, DB_NAME() AS Banco,
       (SELECT compatibility_level FROM sys.databases WHERE name = DB_NAME()) AS NivelCompatibilidade,
       CONVERT(NVARCHAR(128), DATABASEPROPERTYEX(DB_NAME(), N'Collation')) AS CollationBanco,
       (SELECT collation_name FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.ERSOpcoesEscolha') AND name = N'Opcao') AS CollationOpcao,
       CASE WHEN COL_LENGTH(N'HUB.ERSOpcoesEscolha', N'OpcaoPai') IS NULL THEN N'FALTA OpcaoPai' ELSE N'ok' END AS ColunaOpcaoPai,
       CASE WHEN OBJECT_ID(N'HUB.ERSOpcoesEscolha_bkp_taxonomia', N'U') IS NULL THEN N'não existe'
            ELSE N'EXISTE: cópia antiga, não usada; apagar com a reversão da MUD-03 (@ApagarCopiaAntiga = 1)' END AS CopiaAntigaTaxonomia;

SELECT N'1 Colunas' AS Bloco, OBJECT_SCHEMA_NAME(c.object_id) + N'.' + OBJECT_NAME(c.object_id) AS Tabela, c.column_id AS Posicao, c.name AS Coluna,
       TYPE_NAME(c.user_type_id) AS Tipo,
       CASE WHEN TYPE_NAME(c.user_type_id) IN (N'nvarchar', N'nchar') AND c.max_length > 0 THEN c.max_length / 2 ELSE c.max_length END AS Tamanho,
       c.is_nullable AS AceitaNulo, c.is_identity AS Identidade, OBJECT_NAME(c.default_object_id) AS ValorPadrao
FROM sys.columns c
WHERE c.object_id IN (OBJECT_ID(N'HUB.ERSOpcoesEscolha'), OBJECT_ID(N'HUB.ServiceLineL3'), OBJECT_ID(N'HUB.ServiceLineL4'), OBJECT_ID(N'HUB.ServiceLineL5'))
ORDER BY Tabela, c.column_id;

SELECT N'1 Indices' AS Bloco, OBJECT_SCHEMA_NAME(i.object_id) + N'.' + OBJECT_NAME(i.object_id) AS Tabela, i.name AS Indice, i.type_desc AS Tipo,
       i.is_primary_key AS ChavePrimaria, i.is_unique AS Unico,
       COL_NAME(ic.object_id, ic.column_id) AS Coluna, ic.key_ordinal AS OrdemChave, ic.is_included_column AS Incluida
FROM sys.indexes i
JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
WHERE i.object_id IN (OBJECT_ID(N'HUB.ERSOpcoesEscolha'), OBJECT_ID(N'HUB.ServiceLineL3'), OBJECT_ID(N'HUB.ServiceLineL4'), OBJECT_ID(N'HUB.ServiceLineL5'))
ORDER BY Tabela, i.name, ic.is_included_column, ic.key_ordinal, Coluna;

/* ---------- 2. Por lista ---------- */
DECLARE @TelaComTaxonomia BIT = 0;
DECLARE @Tx NCHAR(1) = CASE WHEN @TelaComTaxonomia = 1 THEN N'S' ELSE N'N' END;
DECLARE @Gc NCHAR(1) = CASE WHEN @TelaComTaxonomia = 1 THEN N'N' ELSE N'S' END;
IF OBJECT_ID(N'tempdb..#Opcoes') IS NOT NULL DROP TABLE #Opcoes;
CREATE TABLE #Opcoes (NomeInterno NVARCHAR(200) COLLATE DATABASE_DEFAULT NOT NULL, Lista NVARCHAR(100) COLLATE DATABASE_DEFAULT NULL,
                      Ordem INT NULL, Opcao NVARCHAR(400) COLLATE DATABASE_DEFAULT NOT NULL, OpcaoPai NVARCHAR(400) COLLATE DATABASE_DEFAULT NULL);
IF COL_LENGTH(N'HUB.ERSOpcoesEscolha', N'OpcaoPai') IS NOT NULL
    EXEC(N'INSERT INTO #Opcoes (NomeInterno, Lista, Ordem, Opcao, OpcaoPai) SELECT NomeInterno, Lista, Ordem, Opcao, OpcaoPai FROM [HUB].[ERSOpcoesEscolha];');
ELSE
    INSERT INTO #Opcoes (NomeInterno, Lista, Ordem, Opcao, OpcaoPai) SELECT NomeInterno, Lista, Ordem, Opcao, NULL FROM [HUB].[ERSOpcoesEscolha];

/* Esperado. NaTela: S = usada na tela (data-lista ou radio do dicionário). ListaPaiTela: lista do campo pai na tela (cascata).
   Origem: INTEG = extração da integração (Scripts/HUB/04 bloco 1); G2G = Get to Green (04 bloco 2); BUSINESS = 04 bloco 4;
           TAXO = taxonomia FY27 (MUD-03); HUB = listas do HUB (04 bloco LISTAS DO HUB; esperado = DEV 01/11);
           LEGADO = nome antigo do enum, só no DEV (não usado pela tela nem pelo código; não vai para o ambiente novo). */
DECLARE @Esperado TABLE (NomeInterno NVARCHAR(200) COLLATE DATABASE_DEFAULT PRIMARY KEY, Origem NVARCHAR(10) COLLATE DATABASE_DEFAULT NOT NULL,
                         NaTela NCHAR(1) NOT NULL, Esperado INT NULL, FonteEsperado NVARCHAR(60) COLLATE DATABASE_DEFAULT NOT NULL,
                         ListaPaiTela NVARCHAR(200) COLLATE DATABASE_DEFAULT NULL, EspacoDuploEsperado INT NULL, InvisivelEsperado INT NULL);
INSERT INTO @Esperado (NomeInterno, Origem, NaTela, Esperado, FonteEsperado, ListaPaiTela) VALUES
    /* Integração, usadas na tela (18) */
    (N'StageName', N'INTEG', N'S', 10, N'06', NULL),
    (N'gCRM_Source_of_Opportunity__c', N'INTEG', N'S', 7, N'06', NULL),
    (N'Type', N'INTEG', N'S', 3, N'06', NULL),
    (N'gCRM_Country__c', N'INTEG', N'S', 252, N'06', NULL),
    (N'CurrencyIsoCode', N'INTEG', N'S', 156, N'06', NULL),
    (N'gCRM_Billing_Arrangement__c', N'INTEG', N'S', 9, N'06', NULL),
    (N'gCRM_Are_Assets_Involved__c', N'INTEG', N'S', 2, N'06', NULL),
    (N'gCRM_Are_There_Opportunity_Alliances__c', N'INTEG', N'S', 2, N'06', NULL),
    (N'gCRM_Client_Service_L1__c', N'INTEG', @Gc, 5, N'06', NULL),
    (N'gCRM_Function_Level_2__c', N'INTEG', @Gc, 25, N'06', N'gCRM_Client_Service_L1__c'),
    (N'gCRM_Function_Level_3__c', N'INTEG', @Gc, 66, N'06', N'gCRM_Function_Level_2__c'),
    (N'gCRM_Office_Location__c', N'INTEG', N'S', 1679, N'06', NULL),
    (N'gCRM_Is_this_a_Parent_Framework_Agreemen__c', N'INTEG', N'S', 2, N'06', NULL),
    (N'gCRM_Is_this_a_Child_Framework_Agreement__c', N'INTEG', N'S', 2, N'06', NULL),
    (N'gCRM_Are_Orals_Anticipated__c', N'INTEG', N'S', 2, N'06', NULL),
    (N'gCRM_Will_There_Be_An_RFP_Process__c', N'INTEG', N'S', 2, N'06', NULL),
    (N'gCRM_Engagement_Industry__c', N'INTEG', N'S', 7, N'06', NULL),
    (N'gCRM_Engagement_Sector__c', N'INTEG', N'S', 21, N'06', N'gCRM_Engagement_Industry__c'),
    /* Integração, fora da tela (22) */
    (N'gCRM_Access_Type__c', N'INTEG', N'N', 4, N'06', NULL),
    (N'gCRM_Additional_Closed_Reasons__c', N'INTEG', N'N', 28, N'06', NULL),
    (N'gCRM_Attributable_To_TPP_Pref_Provider__c', N'INTEG', N'N', 2, N'06', NULL),
    (N'Bid_Type__c', N'INTEG', N'N', 3, N'06', NULL),
    (N'gCRM_Function_Level_1__c', N'INTEG', N'N', 5, N'06', NULL),
    (N'gCRM_Data_Admin_Group__c', N'INTEG', N'N', 60, N'06', NULL),
    (N'ForecastCategory', N'INTEG', N'N', 6, N'06', NULL),
    (N'ForecastCategoryName', N'INTEG', N'N', 5, N'06', NULL),
    (N'Green_Dot_US__c', N'INTEG', N'N', 5, N'06', NULL),
    (N'gCRM_Industry__c', N'INTEG', N'N', 7, N'06', NULL),
    (N'gCRM_Is_FastTrack_Opportunity__c', N'INTEG', N'N', 2, N'06', NULL),
    (N'LeadSource', N'INTEG', N'N', 11, N'06', NULL),
    (N'gCRM_Primary_Categorisation__c', N'INTEG', N'N', 13, N'06', NULL),
    (N'gCRM_Reason_for_Won_Lost_Abandoned__c', N'INTEG', N'N', 29, N'06', NULL),
    (N'gCRM_Primary_Cluster__c', N'INTEG', N'N', 107, N'06', NULL),
    (N'gCRM_Referral_Source_Category__c', N'INTEG', N'N', 8, N'06', NULL),
    (N'gCRM_Renewal_Status__c', N'INTEG', N'N', 5, N'06', NULL),
    (N'gCRM_Brand_Rating__c', N'INTEG', N'N', 3, N'06', NULL),
    (N'gCRM_Orals_Rating__c', N'INTEG', N'N', 3, N'06', NULL),
    (N'gCRM_Pricing_Rating__c', N'INTEG', N'N', 3, N'06', NULL),
    (N'gCRM_Solution_Rating__c', N'INTEG', N'N', 3, N'06', NULL),
    (N'gCRM_Team_Rating__c', N'INTEG', N'N', 3, N'06', NULL),
    /* Taxonomia FY27 (MUD-03): na tela depois da MUD-04 */
    (N'ClientServiceLevel1', N'TAXO', @Tx, 4, N'MUD-03', NULL),
    (N'ClientServiceLevel2', N'TAXO', @Tx, 16, N'MUD-03', N'ClientServiceLevel1'),
    (N'ClientServiceLevel3', N'TAXO', @Tx, 45, N'MUD-03', N'ClientServiceLevel2'),
    (N'ClientServiceLevel4', N'TAXO', @Tx, 118, N'MUD-03', N'ClientServiceLevel3'),
    (N'LocalClientServiceLevel', N'TAXO', @Tx, 710, N'MUD-03', N'ClientServiceLevel4'),
    /* Get to Green e Business */
    (N'G2G_Status', N'G2G', N'S', 4, N'13', NULL),
    (N'G2G_Incumbent', N'G2G', N'S', 3, N'13', NULL),
    (N'G2G_YesNoNA', N'G2G', N'S', 3, N'13', NULL),
    (N'Business', N'BUSINESS', N'S', 4, N'14', NULL),
    /* Listas do HUB (24): esperado = DEV 01/11 (DB-02), pelo nome antigo quando o 14 copia */
    (N'CidadedeEmissaodoFaturamento', N'HUB', N'S', 14, N'DEV 01/11 (CidadeEmissaoFaturamento)', NULL),
    (N'DeloitteparaoFaturamento', N'HUB', N'S', 8, N'DEV 01/11 (Deloitte_Para_Faturamento)', NULL),
    (N'HaveraInteracaoEntidadeLocal', N'HUB', N'S', 2, N'DEV 01/11 (InteracaoLocal)', NULL),
    (N'HonorariosContingentes', N'HUB', N'S', 2, N'DEV 01/11 (HonorariosContigentes)', NULL),
    (N'InvestorDevelopInnovationEngagement', N'HUB', N'S', 2, N'DEV 01/11 (InvestInnovation)', NULL),
    (N'OfferClassifiedAsNonTraditionalBM', N'HUB', N'S', 2, N'DEV 01/11 (BusinessModel)', NULL),
    (N'Oralliance', N'HUB', N'S', 2, N'DEV 01/11 (EcosystemAlliances)', NULL),
    (N'PDD', N'HUB', N'S', 2, N'DEV 01/11 (PD)', NULL),
    (N'RiscoCliente', N'HUB', N'S', 3, N'DEV 01/11 (ClassificacaoRiscoCliente)', NULL),
    (N'RiscoTrabalho', N'HUB', N'S', 3, N'DEV 01/11 (ClassificacaoRiscoTrabalho)', NULL),
    (N'ServiceClassifiedAsInnovation', N'HUB', N'S', 2, N'DEV 01/11 (Innovation)', NULL),
    (N'NivelSuporte', N'HUB', N'S', 2, N'DEV 01/11', NULL),
    (N'Operate', N'HUB', N'S', 2, N'DEV 01/11', NULL),
    (N'OperateType', N'HUB', N'S', 2, N'DEV 01/11', NULL),
    (N'OutrasEmpresasEnvolvidas', N'HUB', N'S', 2, N'DEV 01/11', NULL),
    (N'OutrasServiceLines', N'HUB', N'S', 2, N'DEV 01/11', NULL),
    (N'Riscofinal', N'HUB', N'S', 3, N'DEV 01/11 (RiscoFinal)', NULL),
    (N'StrategicGrowthOffering', N'HUB', N'S', 6, N'DEV 01/11', NULL),
    (N'TipoDocumento', N'HUB', N'S', 3, N'DEV 01/11', NULL),
    (N'TipoEngagement', N'HUB', N'S', 3, N'DEV 01/11', NULL),
    (N'TipoRequisicao', N'HUB', N'S', 7, N'DEV 01/11', NULL),
    (N'TipoTarget', N'HUB', N'S', 6, N'DEV 01/11', NULL),
    (N'UtilizacaoTerceiros', N'HUB', N'S', 2, N'DEV 01/11', NULL),
    (N'PON', N'HUB', N'S', NULL, N'sem origem [VALIDAR]', NULL),
    /* Legado do DEV (nome antigo do enum): só no DEV */
    (N'Apoio', N'LEGADO', N'N', 6, N'DEV 01/11', NULL),
    (N'BCKStatus', N'LEGADO', N'N', 6, N'DEV 01/11', NULL),
    (N'Billing_Arrangement', N'LEGADO', N'N', 9, N'DEV 01/11', NULL),
    (N'BusinessModel', N'LEGADO', N'N', 2, N'DEV 01/11', NULL),
    (N'CidadeEmissaoFaturamento', N'LEGADO', N'N', 14, N'DEV 01/11', NULL),
    (N'ClassificacaoRiscoCliente', N'LEGADO', N'N', 3, N'DEV 01/11', NULL),
    (N'ClassificacaoRiscoTrabalho', N'LEGADO', N'N', 3, N'DEV 01/11', NULL),
    (N'DCCSStatus', N'LEGADO', N'N', 7, N'DEV 01/11', NULL),
    (N'Deloitte_Para_Faturamento', N'LEGADO', N'N', 8, N'DEV 01/11', NULL),
    (N'DESCStatus', N'LEGADO', N'N', 6, N'DEV 01/11', NULL),
    (N'DRMSStatus', N'LEGADO', N'N', 11, N'DEV 01/11', NULL),
    (N'EcosystemAlliances', N'LEGADO', N'N', 2, N'DEV 01/11', NULL),
    (N'EngagementStatus', N'LEGADO', N'N', 7, N'DEV 01/11', NULL),
    (N'HonorariosContigentes', N'LEGADO', N'N', 2, N'DEV 01/11', NULL),
    (N'Innovation', N'LEGADO', N'N', 2, N'DEV 01/11', NULL),
    (N'InteracaoLocal', N'LEGADO', N'N', 2, N'DEV 01/11', NULL),
    (N'InvestInnovation', N'LEGADO', N'N', 2, N'DEV 01/11', NULL),
    (N'MitigacaoRiscoStatus', N'LEGADO', N'N', 6, N'DEV 01/11', NULL),
    (N'NovoBackgroundCheck', N'LEGADO', N'N', 2, N'DEV 01/11', NULL),
    (N'Opportunity_Type', N'LEGADO', N'N', 3, N'DEV 01/11', NULL),
    (N'OpportunityStatus', N'LEGADO', N'N', 7, N'DEV 01/11', NULL),
    (N'OrigemOportunidade', N'LEGADO', N'N', 7, N'DEV 01/11', NULL),
    (N'PagamentoDespesas', N'LEGADO', N'N', 2, N'DEV 01/11', NULL),
    (N'PD', N'LEGADO', N'N', 2, N'DEV 01/11', NULL),
    (N'PlanilhaHorasStatus', N'LEGADO', N'N', 6, N'DEV 01/11', NULL),
    (N'Prioridade', N'LEGADO', N'N', 3, N'DEV 01/11', NULL),
    (N'PropostaStatus', N'LEGADO', N'N', 6, N'DEV 01/11', NULL),
    (N'ServiceLinesAdicionais', N'LEGADO', N'N', 8, N'DEV 01/11', NULL),
    (N'SmartnetStatus', N'LEGADO', N'N', 6, N'DEV 01/11', NULL),
    (N'SRMStatus', N'LEGADO', N'N', 6, N'DEV 01/11', NULL),
    (N'SRStatus', N'LEGADO', N'N', 9, N'DEV 01/11', NULL);

/* Texto esperado nas listas da taxonomia (igual à fonte): 1 opção com espaço duplo interno no Local CSL
   (A.M.S. - 3rd party  Global Trade) e 1 com NCHAR(8203) no fim no CSL4 (Marketing, Commerce & Product DF&O). */
UPDATE @Esperado SET EspacoDuploEsperado = 0, InvisivelEsperado = 0 WHERE Origem = N'TAXO';
UPDATE @Esperado SET EspacoDuploEsperado = 1 WHERE NomeInterno = N'LocalClientServiceLevel';
UPDATE @Esperado SET InvisivelEsperado = 1 WHERE NomeInterno = N'ClientServiceLevel4';

;WITH nomes AS (
    SELECT NomeInterno FROM @Esperado
    UNION
    SELECT DISTINCT NomeInterno FROM #Opcoes),
agg AS (
    SELECT o.NomeInterno,
           COUNT(*) AS Opcoes,
           COUNT(DISTINCT o.Opcao) AS Distintas,
           COUNT(DISTINCT o.Opcao COLLATE Latin1_General_BIN2) AS DistintasBinario,
           SUM(CASE WHEN o.OpcaoPai IS NULL THEN 0 ELSE 1 END) AS ComPai,
           SUM(CASE WHEN DATALENGTH(o.Opcao) <> DATALENGTH(LTRIM(RTRIM(o.Opcao)))
                     OR LEFT(o.Opcao, 1) COLLATE Latin1_General_BIN2 IN (NCHAR(9), NCHAR(10), NCHAR(13))
                     OR RIGHT(o.Opcao, 1) COLLATE Latin1_General_BIN2 IN (NCHAR(9), NCHAR(10), NCHAR(13)) THEN 1 ELSE 0 END) AS EspacoPontas,
           SUM(CASE WHEN LTRIM(RTRIM(o.Opcao)) COLLATE Latin1_General_BIN2 LIKE N'%  %' THEN 1 ELSE 0 END) AS EspacoDuploInterno,
           SUM(CASE WHEN CHARINDEX(NCHAR(160) COLLATE Latin1_General_BIN2, o.Opcao COLLATE Latin1_General_BIN2) > 0
                     OR CHARINDEX(NCHAR(8203) COLLATE Latin1_General_BIN2, o.Opcao COLLATE Latin1_General_BIN2) > 0
                     OR CHARINDEX(NCHAR(65279) COLLATE Latin1_General_BIN2, o.Opcao COLLATE Latin1_General_BIN2) > 0
                     OR CHARINDEX(NCHAR(9) COLLATE Latin1_General_BIN2, o.Opcao COLLATE Latin1_General_BIN2) > 0
                     OR CHARINDEX(NCHAR(10) COLLATE Latin1_General_BIN2, o.Opcao COLLATE Latin1_General_BIN2) > 0
                     OR CHARINDEX(NCHAR(13) COLLATE Latin1_General_BIN2, o.Opcao COLLATE Latin1_General_BIN2) > 0 THEN 1 ELSE 0 END) AS CaractereInvisivel,
           COUNT(DISTINCT ISNULL(o.Lista, N'')) AS Origens,
           MAX(LEN(o.Opcao)) AS MaiorTexto,
           MIN(o.Lista) AS Lista,
           CHECKSUM_AGG(DISTINCT BINARY_CHECKSUM(o.Opcao, ISNULL(o.OpcaoPai, N''))) AS AssinaturaTextos,
           CHECKSUM_AGG(DISTINCT BINARY_CHECKSUM(o.Opcao, o.Ordem)) AS AssinaturaOrdem
    FROM #Opcoes o
    GROUP BY o.NomeInterno),
pai AS (
    SELECT e.NomeInterno, COUNT(*) AS PaiForaDaListaPai
    FROM @Esperado e
    JOIN #Opcoes f ON f.NomeInterno = e.NomeInterno
    WHERE e.ListaPaiTela IS NOT NULL
      AND (f.OpcaoPai IS NULL OR NOT EXISTS (SELECT 1 FROM #Opcoes p WHERE p.NomeInterno = e.ListaPaiTela
                                              AND p.Opcao COLLATE Latin1_General_BIN2 = f.OpcaoPai COLLATE Latin1_General_BIN2))
    GROUP BY e.NomeInterno)
SELECT N'2 Listas' AS Bloco, n.NomeInterno, ISNULL(e.Origem, N'OUTRA') AS Origem, ISNULL(e.NaTela, N'N') AS NaTela, a.Lista,
       ISNULL(a.Opcoes, 0) AS Opcoes, e.Esperado, ISNULL(e.FonteEsperado, N'') AS FonteEsperado,
       ISNULL(a.Opcoes, 0) - ISNULL(a.Distintas, 0) AS Duplicadas,
       ISNULL(a.DistintasBinario, 0) - ISNULL(a.Distintas, 0) AS VariantesMaiusculaAcento,
       e.ListaPaiTela, ISNULL(a.ComPai, 0) AS ComPai, ISNULL(p.PaiForaDaListaPai, 0) AS PaiForaDaListaPai,
       ISNULL(a.EspacoPontas, 0) AS EspacoPontas, ISNULL(a.EspacoDuploInterno, 0) AS EspacoDuploInterno, e.EspacoDuploEsperado,
       ISNULL(a.CaractereInvisivel, 0) AS CaractereInvisivel, e.InvisivelEsperado, a.Origens,
       a.MaiorTexto, a.AssinaturaTextos, a.AssinaturaOrdem,
       CASE
           WHEN ISNULL(a.Opcoes, 0) = 0 AND e.Origem = N'LEGADO' THEN N'ausente (legado, esperado fora do DEV)'
           WHEN ISNULL(a.Opcoes, 0) = 0 AND e.NomeInterno = N'PON' THEN N'vazia (sem origem)'
           WHEN ISNULL(a.Opcoes, 0) = 0 AND e.Origem = N'TAXO' AND e.NaTela = N'N' THEN N'ausente (MUD-03 ainda não rodou)'
           WHEN ISNULL(a.Opcoes, 0) = 0 AND e.NaTela = N'S' THEN N'FALTA'
           WHEN e.NomeInterno IS NULL THEN N'fora do inventário'
           WHEN e.Esperado IS NOT NULL AND ISNULL(a.Distintas, 0) <> e.Esperado THEN N'DIVERGE'
           WHEN ISNULL(a.Opcoes, 0) <> ISNULL(a.Distintas, 0) THEN N'DUPLICADA'
           WHEN e.Origem = N'TAXO' AND a.Origens > 1 THEN N'ORIGEM MISTA'
           WHEN e.Origem = N'TAXO' AND (a.EspacoPontas > 0 OR a.EspacoDuploInterno <> e.EspacoDuploEsperado
                                       OR a.CaractereInvisivel <> e.InvisivelEsperado) THEN N'TEXTO DIVERGE DA FONTE'
           WHEN e.ListaPaiTela IS NOT NULL AND ISNULL(p.PaiForaDaListaPai, 0) > 0 AND e.NaTela = N'S' THEN N'CASCATA INCOMPLETA'
           WHEN e.ListaPaiTela IS NOT NULL AND ISNULL(p.PaiForaDaListaPai, 0) > 0 THEN N'cascata incompleta (fora da tela)'
           ELSE N'ok'
       END AS Situacao
FROM nomes n
LEFT JOIN @Esperado e ON e.NomeInterno = n.NomeInterno
LEFT JOIN agg a ON a.NomeInterno = n.NomeInterno
LEFT JOIN pai p ON p.NomeInterno = n.NomeInterno
ORDER BY CASE ISNULL(e.Origem, N'OUTRA') WHEN N'HUB' THEN 1 WHEN N'BUSINESS' THEN 2 WHEN N'TAXO' THEN 3 WHEN N'INTEG' THEN 4 WHEN N'G2G' THEN 5 WHEN N'LEGADO' THEN 7 ELSE 6 END,
         ISNULL(e.NaTela, N'N') DESC, n.NomeInterno;

SELECT N'2 Totais' AS Bloco, ISNULL(e.Origem, N'OUTRA') AS Origem, COUNT(DISTINCT o.NomeInterno) AS Listas, COUNT(*) AS Opcoes
FROM #Opcoes o LEFT JOIN @Esperado e ON e.NomeInterno = o.NomeInterno
GROUP BY ISNULL(e.Origem, N'OUTRA')
ORDER BY Origem;

/* Cada opção de lista em cascata cujo pai não existe na lista do campo pai (texto exato): não aparece na tela */
SELECT N'2 Cascata' AS Bloco, e.NomeInterno, e.NaTela, e.ListaPaiTela, f.Opcao, f.OpcaoPai
FROM @Esperado e
JOIN #Opcoes f ON f.NomeInterno = e.NomeInterno
WHERE e.ListaPaiTela IS NOT NULL
  AND (f.OpcaoPai IS NULL OR NOT EXISTS (SELECT 1 FROM #Opcoes p WHERE p.NomeInterno = e.ListaPaiTela
                                          AND p.Opcao COLLATE Latin1_General_BIN2 = f.OpcaoPai COLLATE Latin1_General_BIN2))
ORDER BY e.NomeInterno, f.Opcao;

DROP TABLE #Opcoes;

/* ---------- 3. Service Lines por nível ---------- */
SELECT N'3 Service Lines' AS Bloco, N'ServiceLineL3' AS Nivel, COUNT(*) AS Linhas,
       COUNT(DISTINCT c.ServiceLineL3) AS Distintas,
       SUM(CASE WHEN ISNULL(LTRIM(RTRIM(c.ServiceLineL3)), N'') = N'' THEN 1 ELSE 0 END) AS Vazias,
       COUNT(c.ServiceLineL3) - COUNT(DISTINCT c.ServiceLineL3) AS Duplicadas,
       0 AS SemPai,
       MAX(LEN(c.ServiceLineL3)) AS MaiorTexto,
       CHECKSUM_AGG(DISTINCT BINARY_CHECKSUM(c.ServiceLineL3)) AS AssinaturaTextos
FROM [HUB].[ServiceLineL3] c
UNION ALL
SELECT N'3 Service Lines', N'ServiceLineL4', COUNT(*),
       (SELECT COUNT(*) FROM (SELECT DISTINCT ServiceLineL3, ServiceLineL4 FROM [HUB].[ServiceLineL4] WHERE ServiceLineL4 IS NOT NULL) x),
       SUM(CASE WHEN ISNULL(LTRIM(RTRIM(c.ServiceLineL4)), N'') = N'' THEN 1 ELSE 0 END),
       (SELECT COUNT(*) FROM [HUB].[ServiceLineL4] WHERE ServiceLineL4 IS NOT NULL)
         - (SELECT COUNT(*) FROM (SELECT DISTINCT ServiceLineL3, ServiceLineL4 FROM [HUB].[ServiceLineL4] WHERE ServiceLineL4 IS NOT NULL) x),
       SUM(CASE WHEN p.ServiceLineL3 IS NULL THEN 1 ELSE 0 END),
       MAX(LEN(c.ServiceLineL4)),
       CHECKSUM_AGG(DISTINCT BINARY_CHECKSUM(c.ServiceLineL3, c.ServiceLineL4))
FROM [HUB].[ServiceLineL4] c
LEFT JOIN (SELECT DISTINCT ServiceLineL3 FROM [HUB].[ServiceLineL3]) p ON p.ServiceLineL3 = c.ServiceLineL3
UNION ALL
SELECT N'3 Service Lines', N'ServiceLineL5', COUNT(*),
       (SELECT COUNT(*) FROM (SELECT DISTINCT ServiceLineL4, ServiceLineL5 FROM [HUB].[ServiceLineL5] WHERE ServiceLineL5 IS NOT NULL) x),
       SUM(CASE WHEN ISNULL(LTRIM(RTRIM(c.ServiceLineL5)), N'') = N'' THEN 1 ELSE 0 END),
       (SELECT COUNT(*) FROM [HUB].[ServiceLineL5] WHERE ServiceLineL5 IS NOT NULL)
         - (SELECT COUNT(*) FROM (SELECT DISTINCT ServiceLineL4, ServiceLineL5 FROM [HUB].[ServiceLineL5] WHERE ServiceLineL5 IS NOT NULL) x),
       SUM(CASE WHEN p.ServiceLineL4 IS NULL THEN 1 ELSE 0 END),
       MAX(LEN(c.ServiceLineL5)),
       CHECKSUM_AGG(DISTINCT BINARY_CHECKSUM(c.ServiceLineL4, c.ServiceLineL5))
FROM [HUB].[ServiceLineL5] c
LEFT JOIN (SELECT DISTINCT ServiceLineL4 FROM [HUB].[ServiceLineL4]) p ON p.ServiceLineL4 = c.ServiceLineL4;

/* ---------- 4. Service Line L4 por L3 (cascata da tela) ---------- */
SELECT N'4 L4 por L3' AS Bloco, ISNULL(p.ServiceLineL3, c.ServiceLineL3) AS ServiceLineL3,
       COUNT(c.Id) AS QtdL4, COUNT(DISTINCT c.ServiceLineL4) AS QtdL4Distintas,
       CHECKSUM_AGG(DISTINCT BINARY_CHECKSUM(c.ServiceLineL4)) AS AssinaturaL4,
       CASE WHEN p.ServiceLineL3 IS NULL THEN N'L3 inexistente' WHEN COUNT(c.Id) = 0 THEN N'L3 sem L4' ELSE N'ok' END AS Situacao
FROM (SELECT DISTINCT ServiceLineL3 FROM [HUB].[ServiceLineL3]) p
FULL JOIN [HUB].[ServiceLineL4] c ON c.ServiceLineL3 = p.ServiceLineL3
GROUP BY p.ServiceLineL3, ISNULL(p.ServiceLineL3, c.ServiceLineL3)
ORDER BY 2;
GO
SET NOEXEC OFF;
GO
