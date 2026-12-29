SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Diagnóstico completo do banco para a tela de solicitações (SOMENTE LEITURA). Rodar depois do 06.
   Troque @Email e rode tudo de uma vez (F5). Cada bloco devolve um resultado numerado (coluna Bloco).
   Regra de leitura: linha com Situacao = 'FALTA', 'DIVERGE', 'DUPLICADO' ou 'BLOQUEIA' precisa de ação.
   Blocos vazios = ok, exceto os blocos 8, 9, 11 e 12, que são informativos. Os blocos 06b, 15 e 16 sempre trazem linhas:
   olhe a coluna Situacao.
   ===================================================================================== */
SET NOCOUNT ON;
DECLARE @Email NVARCHAR(255) = N'informe.o.email@empresa.com';   -- <<< e-mail do usuário a conferir

/* 1. Objetos */
SELECT '01 Objetos' AS Bloco, v.Nome, CASE WHEN OBJECT_ID(v.Nome) IS NULL THEN 'FALTA' ELSE 'ok' END AS Situacao
FROM (VALUES ('HUB.HUBOpportunities'),('HUB.HUBOpportunitySplit'),('HUB.ERSOpcoesEscolha'),('HUB.fn_GetOpportunitiesByUserAccess'),
             ('HUB.ServiceLineL3'),('HUB.ServiceLineL4'),('HUB.ServiceLineL5'),
             ('Identity.Permission'),('Identity.SystemProfilePermission'),('Identity.SystemProfile'),('Identity.UserSystemProfile'),('Identity.[User]')) v(Nome);

/* 2. Colunas que a API lê: existe e tem o tipo/tamanho esperado */
DECLARE @Esperadas TABLE (Tabela SYSNAME, Coluna SYSNAME, Tipo SYSNAME, Tamanho VARCHAR(10));
INSERT INTO @Esperadas VALUES
    ('HUB.HUBOpportunities','StatusSolicitacao','int',NULL),
    ('HUB.HUBOpportunities','CriadoPorEmail','nvarchar','510'),
    ('HUB.HUBOpportunities','ModificadoPorEmail','nvarchar','510'),
    ('HUB.HUBOpportunities','DataSubmissao','datetime2',NULL),
    ('HUB.HUBOpportunities','ExclusaoLogica','bit',NULL),
    ('HUB.HUBOpportunities','Business','nvarchar','20'),
    ('HUB.HUBOpportunities','OpportunityLeaderNome','nvarchar','510'),
    ('HUB.HUBOpportunities','OpportunityLeaderEmail','nvarchar','510'),
    ('HUB.HUBOpportunities','DespesasTransferenciaHonorarios','bit',NULL),
    ('HUB.HUBOpportunities','DespesasFaturamento','bit',NULL),
    ('HUB.HUBOpportunitySplit','Id','bigint',NULL),
    ('HUB.HUBOpportunitySplit','HUBOpportunityId','bigint',NULL),
    ('HUB.HUBOpportunitySplit','Ordem','int',NULL),
    ('HUB.HUBOpportunitySplit','CreatedDate','datetime2',NULL),
    ('HUB.HUBOpportunitySplit','ModifiedDate','datetime2',NULL),
    ('HUB.HUBOpportunities','JupiterOpportunityId','nvarchar','100'),
    ('HUB.HUBOpportunities','Stage','nvarchar','100'),
    ('HUB.HUBOpportunities','Probability','int',NULL),
    ('HUB.HUBOpportunities','PrimaryGeography','nvarchar','200'),
    ('HUB.HUBOpportunities','EnglishAccountName','nvarchar','510'),
    ('HUB.HUBOpportunities','ContractingCurrency','nvarchar','100'),
    ('HUB.ERSOpcoesEscolha','OpcaoPai','nvarchar','800'),
    ('HUB.HUBOpportunities','ImoSgo','nvarchar','510'),
    ('HUB.HUBOpportunities','Recurring','nvarchar','20'),
    ('HUB.HUBOpportunities','EligibleForRenewal','nvarchar','20'),
    ('HUB.HUBOpportunities','ExpectedCloseDate','date',NULL),
    ('HUB.HUBOpportunities','GrossMargin','decimal','5,2'),
    ('HUB.HUBOpportunities','AlternativeDeliveryModels','nvarchar','1000'),
    ('HUB.HUBOpportunities','IsParentFrameworkAgreement','nvarchar','100'),
    ('HUB.HUBOpportunities','IsChildFrameworkAgreement','nvarchar','100'),
    ('HUB.HUBOpportunities','OfficeLocation','nvarchar','510'),
    ('HUB.HUBOpportunities','OpportunityGroupName','nvarchar','510'),
    ('HUB.HUBOpportunities','DeloitteLegalEntity','nvarchar','510'),
    ('HUB.HUBOpportunities','OralsAnticipated','nvarchar','100'),
    ('HUB.HUBOpportunities','RfpProcess','nvarchar','100'),
    ('HUB.HUBOpportunities','OpportunityStartDate','date',NULL),
    ('HUB.HUBOpportunities','EngagementIndustry','nvarchar','510'),
    ('HUB.HUBOpportunities','EngagementSector','nvarchar','510'),
    ('HUB.HUBOpportunities','TagAssignments','nvarchar','1000'),
    ('HUB.HUBOpportunities','G2GOverallRating','nvarchar','100'),
    ('HUB.HUBOpportunities','RelationshipsQ1','nvarchar','100'),
    ('HUB.HUBOpportunities','RelationshipsQ2','nvarchar','20'),
    ('HUB.HUBOpportunities','RelationshipsQ3','nvarchar','20'),
    ('HUB.HUBOpportunities','RelationshipsQ4','nvarchar','20'),
    ('HUB.HUBOpportunities','RelationshipsQ5','nvarchar','2000'),
    ('HUB.HUBOpportunities','RelationshipsQ6','nvarchar','2000'),
    ('HUB.HUBOpportunities','BrandQ1','nvarchar','100'),
    ('HUB.HUBOpportunities','BrandQ2','nvarchar','20'),
    ('HUB.HUBOpportunities','BrandQ3','nvarchar','20'),
    ('HUB.HUBOpportunities','BrandQ4','nvarchar','20'),
    ('HUB.HUBOpportunities','BrandQ5','nvarchar','200'),
    ('HUB.HUBOpportunities','BrandQ6','nvarchar','2000'),
    ('HUB.HUBOpportunities','BrandQ7','nvarchar','2000'),
    ('HUB.HUBOpportunities','TeamQ1','nvarchar','100'),
    ('HUB.HUBOpportunities','TeamQ2','nvarchar','20'),
    ('HUB.HUBOpportunities','TeamQ3','nvarchar','20'),
    ('HUB.HUBOpportunities','TeamQ4','nvarchar','20'),
    ('HUB.HUBOpportunities','TeamQ5','nvarchar','2000'),
    ('HUB.HUBOpportunities','TeamQ6','nvarchar','2000'),
    ('HUB.HUBOpportunities','SolutionQ1','nvarchar','100'),
    ('HUB.HUBOpportunities','SolutionQ2','nvarchar','20'),
    ('HUB.HUBOpportunities','SolutionQ3','nvarchar','20'),
    ('HUB.HUBOpportunities','SolutionQ4','nvarchar','100'),
    ('HUB.HUBOpportunities','SolutionQ5','nvarchar','2000'),
    ('HUB.HUBOpportunities','SolutionQ6','nvarchar','2000'),
    ('HUB.HUBOpportunitySplit','AreAssetsInvolved','nvarchar','100'),
    ('HUB.HUBOpportunitySplit','IncludesGrowthPlatforms','nvarchar','100'),
    ('HUB.HUBOpportunitySplit','SplitLeaderNome','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','SplitLeaderEmail','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','SplitManagerNome','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','SplitManagerEmail','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','MemberFirm','nvarchar','200'),
    ('HUB.HUBOpportunitySplit','SplitAmount','decimal','18,2'),
    ('HUB.HUBOpportunitySplit','SplitGeography','nvarchar','200'),
    ('HUB.HUBOpportunitySplit','SplitAmountUsd','decimal','18,2'),
    ('HUB.HUBOpportunitySplit','ClientServiceLevel1','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','SplitPercentage','decimal','5,2'),
    ('HUB.HUBOpportunitySplit','ClientServiceLevel2','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','GlobalRegionalDeliveryCenter','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','ClientServiceLevel3','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','ClientServiceLevel4','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','LocalClientServiceLevel5','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','LocalClientServiceLevel6','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','LocalClientServiceLevel','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','LocalBusiness','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','ContractingEntity','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','OfficeLocation','nvarchar','510'),
    ('HUB.HUBOpportunitySplit','AdvisePercent','decimal','5,2'),
    ('HUB.HUBOpportunitySplit','AdviseAmount','decimal','18,2'),
    ('HUB.HUBOpportunitySplit','ImplementPercent','decimal','5,2'),
    ('HUB.HUBOpportunitySplit','ImplementAmount','decimal','18,2'),
    ('HUB.HUBOpportunitySplit','OperatePercent','decimal','5,2'),
    ('HUB.HUBOpportunitySplit','OperateAmount','decimal','18,2'),
    ('HUB.HUBOpportunitySplit','NonRecurringAmount','decimal','18,2'),
    ('HUB.HUBOpportunitySplit','RecurringAmountPerYear','decimal','18,2'),
    ('HUB.HUBOpportunitySplit','RecurringAmount','decimal','18,2'),
    ('HUB.HUBOpportunitySplit','ContingentAmount','decimal','18,2');
SELECT '02 Colunas' AS Bloco, e.Tabela, e.Coluna, e.Tipo + ISNULL('(' + e.Tamanho + ')', '') AS Esperado,
       TYPE_NAME(c.user_type_id) + '(' + CASE WHEN TYPE_NAME(c.user_type_id) = 'decimal' THEN CAST(c.[precision] AS VARCHAR) + ',' + CAST(c.scale AS VARCHAR)
                                             ELSE CAST(c.max_length AS VARCHAR) END + ')' AS NoBanco,
       CASE WHEN c.column_id IS NULL THEN 'FALTA'
            WHEN TYPE_NAME(c.user_type_id) <> e.Tipo THEN 'DIVERGE'
            WHEN e.Tipo = 'nvarchar' AND e.Tamanho IS NOT NULL AND c.max_length <> TRY_CAST(e.Tamanho AS INT) THEN 'DIVERGE'
            WHEN e.Tipo = 'decimal' AND e.Tamanho <> CAST(c.[precision] AS VARCHAR) + ',' + CAST(c.scale AS VARCHAR) THEN 'DIVERGE'
            ELSE 'ok' END AS Situacao
FROM @Esperadas e
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(e.Tabela) AND c.name = e.Coluna
WHERE c.column_id IS NULL OR TYPE_NAME(c.user_type_id) <> e.Tipo
   OR (e.Tipo = 'nvarchar' AND e.Tamanho IS NOT NULL AND c.max_length <> TRY_CAST(e.Tamanho AS INT))
   OR (e.Tipo = 'decimal' AND e.Tamanho <> CAST(c.[precision] AS VARCHAR) + ',' + CAST(c.scale AS VARCHAR));
-- 'nvarchar(-1)' = nvarchar(max); tamanho em bytes (nvarchar(255) = 510)

/* 3. Colunas NOT NULL sem default que a API não preenche (insert falharia) */
SELECT '03 NotNull' AS Bloco, OBJECT_SCHEMA_NAME(c.object_id) + '.' + OBJECT_NAME(c.object_id) AS Tabela, c.name AS Coluna, 'BLOQUEIA' AS Situacao
FROM sys.columns c
WHERE c.object_id IN (OBJECT_ID('HUB.HUBOpportunities'), OBJECT_ID('HUB.HUBOpportunitySplit'))
  AND c.is_nullable = 0 AND c.is_identity = 0 AND c.default_object_id = 0 AND c.is_computed = 0
  AND c.name NOT IN ('CreatedDate','StatusSolicitacao','ExclusaoLogica','HUBOpportunityId','Ordem');

/* 4. Split: FK, índice e órfãos */
SELECT '04 Split' AS Bloco, 'FK para HUBOpportunities' AS Item,
       CASE WHEN EXISTS (SELECT 1 FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('HUB.HUBOpportunitySplit')) THEN 'ok' ELSE 'FALTA' END AS Situacao
UNION ALL
SELECT '04 Split', 'Splits sem oportunidade',
       CASE WHEN EXISTS (SELECT 1 FROM HUB.HUBOpportunitySplit s WHERE NOT EXISTS (SELECT 1 FROM HUB.HUBOpportunities o WHERE o.Id = s.HUBOpportunityId)) THEN 'DIVERGE' ELSE 'ok' END;

/* 5. Status: toda solicitação com StatusSolicitacao preenchido */
SELECT '05 Status' AS Bloco, ISNULL(OpportunityStatus, '(nulo)') AS OpportunityStatus, StatusSolicitacao, ExclusaoLogica, COUNT(*) AS Qtd,
       CASE WHEN StatusSolicitacao IS NULL THEN 'FALTA' ELSE 'ok' END AS Situacao
FROM HUB.HUBOpportunities GROUP BY OpportunityStatus, StatusSolicitacao, ExclusaoLogica;

/* 6. Listas do dicionário em HUB.ERSOpcoesEscolha (0 = lista suspensa vazia na tela) */
DECLARE @Listas TABLE (NomeInterno NVARCHAR(255) PRIMARY KEY);
INSERT INTO @Listas VALUES (N'Business'),(N'CidadedeEmissaodoFaturamento'),(N'CurrencyIsoCode'),(N'DeloitteparaoFaturamento'),(N'G2G_Incumbent'),(N'G2G_Status'),(N'G2G_YesNoNA'),(N'HaveraInteracaoEntidadeLocal'),(N'HonorariosContingentes'),(N'InvestorDevelopInnovationEngagement'),(N'NivelSuporte'),(N'OfferClassifiedAsNonTraditionalBM'),(N'Operate'),(N'OperateType'),(N'Oralliance'),(N'OutrasEmpresasEnvolvidas'),(N'OutrasServiceLines'),(N'PDD'),(N'PON'),(N'RiscoCliente'),(N'RiscoTrabalho'),(N'Riscofinal'),(N'ServiceClassifiedAsInnovation'),(N'StageName'),(N'StrategicGrowthOffering'),(N'TipoDocumento'),(N'TipoEngagement'),(N'TipoRequisicao'),(N'TipoTarget'),(N'Type'),(N'UtilizacaoTerceiros'),(N'gCRM_Are_Assets_Involved__c'),(N'gCRM_Are_Orals_Anticipated__c'),(N'gCRM_Are_There_Opportunity_Alliances__c'),(N'gCRM_Billing_Arrangement__c'),(N'gCRM_Client_Service_L1__c'),(N'gCRM_Country__c'),(N'gCRM_Engagement_Industry__c'),(N'gCRM_Engagement_Sector__c'),(N'gCRM_Function_Level_2__c'),(N'gCRM_Function_Level_3__c'),(N'gCRM_Is_this_a_Child_Framework_Agreement__c'),(N'gCRM_Is_this_a_Parent_Framework_Agreemen__c'),(N'gCRM_Office_Location__c'),(N'gCRM_Source_of_Opportunity__c'),(N'gCRM_Will_There_Be_An_RFP_Process__c');
SELECT '06 Listas' AS Bloco, l.NomeInterno, COUNT(o.Id) AS Opcoes, CASE WHEN COUNT(o.Id) = 0 THEN 'FALTA' ELSE 'ok' END AS Situacao
FROM @Listas l LEFT JOIN HUB.ERSOpcoesEscolha o ON o.NomeInterno = l.NomeInterno
GROUP BY l.NomeInterno ORDER BY COUNT(o.Id), l.NomeInterno;

/* 6b. Listas em cascata (CSL2, CSL3, Engagement Sector): opções sem OpcaoPai não aparecem na tela */
IF COL_LENGTH('HUB.ERSOpcoesEscolha', 'OpcaoPai') IS NULL
    SELECT '06b Cascata' AS Bloco, 'Coluna OpcaoPai' AS NomeInterno, 0 AS SemPai, 'FALTA' AS Situacao;
ELSE
    EXEC(N'SELECT ''06b Cascata'' AS Bloco, NomeInterno, SUM(CASE WHEN OpcaoPai IS NULL THEN 1 ELSE 0 END) AS SemPai,
                CASE WHEN SUM(CASE WHEN OpcaoPai IS NULL THEN 1 ELSE 0 END) > 0 THEN ''FALTA'' ELSE ''ok'' END AS Situacao
           FROM HUB.ERSOpcoesEscolha
           WHERE NomeInterno IN (N''gCRM_Function_Level_2__c'', N''gCRM_Function_Level_3__c'', N''gCRM_Engagement_Sector__c'')
           GROUP BY NomeInterno;');

/* 7. Permissões duplicadas (mesmo tipo e URL mais de uma vez) */
SELECT '07 PermDuplicada' AS Bloco, p.[Type], p.Url, COUNT(*) AS Vezes, MIN(p.Id) AS PrimeiroId, MAX(p.Id) AS UltimoId, 'DUPLICADO' AS Situacao
FROM [Identity].[Permission] p
WHERE p.Url LIKE '/FormularioSolicitacao%' OR p.Url LIKE '/HUB%'
GROUP BY p.[Type], p.Url HAVING COUNT(*) > 1;

/* 8. Perfis do sistema (informativo) e quantas das 15 URLs da tela cada um tem */
DECLARE @Urls TABLE (Url NVARCHAR(450) PRIMARY KEY);
INSERT INTO @Urls VALUES (N'/FormularioSolicitacao'),(N'/FormularioSolicitacao/Index'),(N'/FormularioSolicitacao/Novo'),(N'/FormularioSolicitacao/Editar/{id}'),(N'/FormularioSolicitacao/Detalhes/{id}'),(N'/FormularioSolicitacao/Listar'),(N'/FormularioSolicitacao/Resumo'),(N'/FormularioSolicitacao/Obter/{id}'),(N'/FormularioSolicitacao/SalvarRascunho'),(N'/FormularioSolicitacao/Submeter'),(N'/FormularioSolicitacao/Excluir/{id}'),(N'/FormularioSolicitacao/Opcoes'),(N'/FormularioSolicitacao/ServiceLines3'),(N'/FormularioSolicitacao/ServiceLines4'),(N'/FormularioSolicitacao/BuscarPessoas');
SELECT '08 Perfis' AS Bloco, s.Id, s.[Name],
       (SELECT COUNT(DISTINCT p.Url) FROM [Identity].[SystemProfilePermission] spp JOIN [Identity].[Permission] p ON p.Id = spp.PermissionId
        WHERE spp.SystemProfileId = s.Id AND p.[Type] = 'frontend' AND p.Url IN (SELECT Url FROM @Urls)) AS UrlsDaTela_de15,
       (SELECT COUNT(*) FROM [Identity].[UserSystemProfile] usp WHERE usp.SystemProfileId = s.Id) AS Usuarios
FROM [Identity].[SystemProfile] s ORDER BY s.Id;

/* 9. Seu usuário e perfis (informativo) */
SELECT '09 Usuario' AS Bloco, u.UserID, u.Email, u.IsActive, usp.SystemProfileId, s.[Name] AS Perfil
FROM [Identity].[User] u
LEFT JOIN [Identity].[UserSystemProfile] usp ON usp.UserId = u.UserID
LEFT JOIN [Identity].[SystemProfile] s ON s.Id = usp.SystemProfileId
WHERE u.Email = @Email;

/* 10. URL da tela x cada perfil do seu usuário */
SELECT '10 Acesso' AS Bloco, x.Url, usp.SystemProfileId, 'FALTA' AS Situacao
FROM @Urls x
CROSS JOIN [Identity].[UserSystemProfile] usp
JOIN [Identity].[User] u ON u.UserID = usp.UserId AND u.Email = @Email
WHERE NOT EXISTS (SELECT 1 FROM [Identity].[Permission] p JOIN [Identity].[SystemProfilePermission] spp ON spp.PermissionId = p.Id
                  WHERE p.[Type] = 'frontend' AND p.Url = x.Url AND spp.SystemProfileId = usp.SystemProfileId)
ORDER BY usp.SystemProfileId, x.Url;

/* 11. Menu do HUB por perfil (informativo; o esperado é só /FormularioSolicitacao ligado) */
SELECT '11 Menu' AS Bloco, p.Id, p.[Key], p.Url, spp.SystemProfileId,
       CASE WHEN p.Url = '/HUB/Index' AND spp.SystemProfileId IS NOT NULL
             AND EXISTS (SELECT 1 FROM [Identity].[Permission] WHERE [Type] = 'menu' AND Url = '/FormularioSolicitacao') THEN 'DUPLICADO' ELSE 'ok' END AS Situacao
FROM [Identity].[Permission] p
LEFT JOIN [Identity].[SystemProfilePermission] spp ON spp.PermissionId = p.Id
WHERE p.[Type] = 'menu' AND (p.Url LIKE '/HUB%' OR p.Url LIKE '/FormularioSolicitacao%')
ORDER BY p.Url, spp.SystemProfileId;

/* 12. Outras chaves de menu iguais à do HUB (informativo: duas telas com a mesma chave no menu) */
SELECT '12 MenuKey' AS Bloco, p.[Key], p.Url, p.[Description]
FROM [Identity].[Permission] p
WHERE p.[Type] = 'menu' AND p.[Key] IN (SELECT [Key] FROM [Identity].[Permission] WHERE [Type] = 'menu' AND Url = '/FormularioSolicitacao');

/* 13. Vínculo perfil x permissão repetido */
SELECT '13 VinculoDuplicado' AS Bloco, spp.SystemProfileId, spp.PermissionId, COUNT(*) AS Vezes, 'DUPLICADO' AS Situacao
FROM [Identity].[SystemProfilePermission] spp
GROUP BY spp.SystemProfileId, spp.PermissionId HAVING COUNT(*) > 1;

/* 14. Dados (informativo) */
SELECT '14 Dados' AS Bloco,
       (SELECT COUNT(*) FROM HUB.HUBOpportunities) AS Oportunidades,
       (SELECT COUNT(*) FROM HUB.HUBOpportunities WHERE ExclusaoLogica = 0) AS NaoExcluidas,
       (SELECT COUNT(*) FROM HUB.HUBOpportunities WHERE CriadoPorEmail = @Email) AS Suas,
       (SELECT COUNT(*) FROM HUB.HUBOpportunitySplit) AS Splits;

/* 15. Índices da lista (scripts 01 e 03): um índice por linha esperada */
SELECT '15 Indices' AS Bloco, e.Tabela, e.Chave, ISNULL(e.Incluida, '') AS Incluida,
       CASE WHEN EXISTS (
            SELECT 1 FROM sys.indexes i
            JOIN sys.index_columns k ON k.object_id = i.object_id AND k.index_id = i.index_id AND k.key_ordinal = 1
            JOIN sys.columns ck ON ck.object_id = k.object_id AND ck.column_id = k.column_id
            WHERE i.object_id = OBJECT_ID(e.Tabela) AND ck.name = e.Chave
              AND (e.Incluida IS NULL OR EXISTS (SELECT 1 FROM sys.index_columns x JOIN sys.columns cx ON cx.object_id = x.object_id AND cx.column_id = x.column_id
                                                 WHERE x.object_id = i.object_id AND x.index_id = i.index_id AND cx.name = e.Incluida)))
            THEN 'ok' ELSE 'FALTA' END AS Situacao
FROM (VALUES ('Opportunity.OpportunitySecurityAccess', 'UserEmail', 'ServiceProjectName'),
             ('Opportunity.OpportunitySecurityAccess', 'ServiceProjectName', 'UserEmail'),
             ('Opportunity.OpportunitySecurityAccess', 'UserName', NULL),
             ('HUB.HUBOpportunities', 'CriadoPorEmail', NULL)) e (Tabela, Chave, Incluida);

/* 16. Regra de acesso da API x HUB.fn_GetOpportunitiesByUserAccess para @Email: as duas têm que ver as mesmas solicitações.
       Pode levar alguns segundos (a função é a consulta lenta que a API deixou de usar). */
;WITH Emails AS (
    SELECT DISTINCT a.UserEmail
    FROM Opportunity.OpportunitySecurityAccess a
    WHERE a.ServiceProjectName IN (SELECT p.ServiceProjectName FROM Opportunity.OpportunitySecurityAccess p WHERE p.UserName = @Email OR p.UserEmail = @Email)
      AND a.UserEmail IS NOT NULL),
Api AS (
    -- mesma regra do repositório da API: criador, projeto em comum, Team Member ativo (MUD-108) e Responsável Hub (MUD-125)
    SELECT o.Id FROM HUB.HUBOpportunities o
    WHERE o.ExclusaoLogica = 0 AND (o.CriadoPorEmail = @Email OR o.CriadoPorEmail IN (SELECT UserEmail FROM Emails)
          OR o.AnalistaAtendimentoEmail = @Email
          OR EXISTS (SELECT 1 FROM HUB.HUBOpportunityTeamMember m WHERE m.HUBOpportunityId = o.Id AND m.Ativo = 1 AND m.UsuarioEmail = @Email))),
Funcao AS (
    SELECT o.Id FROM HUB.HUBOpportunities o
    WHERE o.ExclusaoLogica = 0 AND (o.CriadoPorEmail = @Email OR o.Id IN (SELECT f.Id FROM HUB.fn_GetOpportunitiesByUserAccess(@Email) f))),
Diferenca AS (
    SELECT Id FROM (SELECT Id FROM Api EXCEPT SELECT Id FROM Funcao) x
    UNION ALL
    SELECT Id FROM (SELECT Id FROM Funcao EXCEPT SELECT Id FROM Api) y)
SELECT '16 Acesso' AS Bloco, (SELECT COUNT(*) FROM Api) AS VisiveisApi, (SELECT COUNT(*) FROM Funcao) AS VisiveisFuncao,
       (SELECT COUNT(*) FROM Diferenca) AS Diferentes,
       CASE WHEN (SELECT COUNT(*) FROM Diferenca) = 0 THEN 'ok' ELSE 'DIVERGE' END AS Situacao;
