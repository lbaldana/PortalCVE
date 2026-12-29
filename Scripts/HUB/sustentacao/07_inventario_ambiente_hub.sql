SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Inventário do ambiente do formulário de solicitações (SOMENTE LEITURA)
   Rodar no banco do ambiente (F5), antes e depois de cada aplicação de scripts. Uma grade só:
     Secao | Item | Detalhe | Valor | Situacao | Info | Linha
   - Situacao: OK, FALTA, A MAIS, INFO (só informação) ou vazio.
   - Info: datas e dados que mudam de um ambiente para outro (não entram na comparação).
   - Linha: o que o comparar_inventario.ps1 compara. "##" = comparável; "#i" = informativo.
   Para guardar: clicar com o botão direito na grade > Save Results As... > CSV (ou copiar tudo e colar num .txt).
   Compatível com o nível 120 (sem STRING_AGG, sem funções de JSON) e com o SSMS sem modo SQLCMD.
   ===================================================================================== */
SET NOCOUNT ON;
SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

IF OBJECT_ID('tempdb..#Inv') IS NOT NULL DROP TABLE #Inv;
CREATE TABLE #Inv (Ordem INT IDENTITY(1,1), Secao NVARCHAR(60), Item NVARCHAR(400), Detalhe NVARCHAR(400), Valor NVARCHAR(1000),
                   Situacao NVARCHAR(20), Info NVARCHAR(400), Comparavel BIT NOT NULL DEFAULT (1));

/* 00 Ambiente (informativo) */
INSERT INTO #Inv (Secao, Item, Valor, Comparavel) VALUES
    (N'00 Ambiente', N'Servidor', CAST(@@SERVERNAME AS NVARCHAR(400)), 0),
    (N'00 Ambiente', N'Banco', DB_NAME(), 0),
    (N'00 Ambiente', N'Nível de compatibilidade', CAST((SELECT compatibility_level FROM sys.databases WHERE name = DB_NAME()) AS NVARCHAR(10)), 0),
    (N'00 Ambiente', N'Versão', LEFT(REPLACE(REPLACE(@@VERSION, CHAR(10), N' '), CHAR(13), N' '), 120), 0),
    (N'00 Ambiente', N'Executado em', CONVERT(NVARCHAR(19), GETDATE(), 120), 0);

/* 01 Resumo por script: o que cada script cria (esperado x encontrado) */
DECLARE @Col TABLE (Script NVARCHAR(20), Grupo NVARCHAR(200), Tabela SYSNAME, Coluna SYSNAME);
INSERT INTO @Col VALUES
    (N'MUD-24', N'colunas UtilizarDrmsExistente e NumeroCaseDrms', N'HUB.HUBOpportunities', N'UtilizarDrmsExistente'),
    (N'MUD-24', N'colunas UtilizarDrmsExistente e NumeroCaseDrms', N'HUB.HUBOpportunities', N'NumeroCaseDrms'),
    (N'MUD-32', N'colunas Aba e Responsavel nos tipos de anexo', N'HUB.HUBOpportunityAnexoCategoria', N'Aba'),
    (N'MUD-32', N'colunas Aba e Responsavel nos tipos de anexo', N'HUB.HUBOpportunityAnexoCategoria', N'Responsavel'),
    (N'MUD-55', N'colunas *Json na split', N'HUB.HUBOpportunitySplit', N'CrossBusinessOfferingJson'),
    (N'MUD-55', N'colunas *Json na split', N'HUB.HUBOpportunitySplit', N'ExternalSubcontractorJson'),
    (N'MUD-55', N'colunas *Json na split', N'HUB.HUBOpportunitySplit', N'GrowthPlatformsJson'),
    (N'MUD-55', N'colunas *Json na split', N'HUB.HUBOpportunitySplit', N'AssetJson'),
    (N'MUD-75', N'colunas ClientesAdicionaisJson e PesquisasAdicionaisJson', N'HUB.HUBOpportunities', N'ClientesAdicionaisJson'),
    (N'MUD-75', N'colunas ClientesAdicionaisJson e PesquisasAdicionaisJson', N'HUB.HUBOpportunities', N'PesquisasAdicionaisJson'),
    (N'MUD-85', N'coluna StatusBck', N'HUB.HUBOpportunities', N'StatusBck'),
    (N'MUD-87', N'colunas de status das abas e ID da integração', N'HUB.HUBOpportunities', N'StatusDesc'),
    (N'MUD-87', N'colunas de status das abas e ID da integração', N'HUB.HUBOpportunities', N'StatusSrm'),
    (N'MUD-87', N'colunas de status das abas e ID da integração', N'HUB.HUBOpportunities', N'StatusDccs'),
    (N'MUD-87', N'colunas de status das abas e ID da integração', N'HUB.HUBOpportunities', N'StatusPmr'),
    (N'MUD-87', N'colunas de status das abas e ID da integração', N'HUB.HUBOpportunities', N'StatusDrms'),
    (N'MUD-87', N'colunas de status das abas e ID da integração', N'HUB.HUBOpportunities', N'StatusProposta'),
    (N'MUD-87', N'colunas de status das abas e ID da integração', N'HUB.HUBOpportunities', N'StatusPaf'),
    (N'MUD-87', N'colunas de status das abas e ID da integração', N'HUB.HUBOpportunities', N'StatusEngagement'),
    (N'MUD-87', N'colunas de status das abas e ID da integração', N'HUB.HUBOpportunities', N'JupiterOpportunityId'),
    (N'MUD-88', N'colunas de auditoria dos responsáveis do HUB', N'HUB.HUBOpportunities', N'ResponsavelCelulaAlteradoPor'),
    (N'MUD-88', N'colunas de auditoria dos responsáveis do HUB', N'HUB.HUBOpportunities', N'ResponsavelCelulaAlteradoEm'),
    (N'MUD-88', N'colunas de auditoria dos responsáveis do HUB', N'HUB.HUBOpportunities', N'ResponsavelCSCAlteradoPor'),
    (N'MUD-88', N'colunas de auditoria dos responsáveis do HUB', N'HUB.HUBOpportunities', N'ResponsavelCSCAlteradoEm'),
    (N'MUD-89', N'colunas de Basic Information', N'HUB.HUBOpportunities', N'MotivoEncerramento'),
    (N'MUD-89', N'colunas de Basic Information', N'HUB.HUBOpportunities', N'ComentarioEncerramento'),
    (N'MUD-89', N'colunas de Basic Information', N'HUB.HUBOpportunities', N'BillingArrangementJson'),
    (N'MUD-90', N'colunas do Framework Agreement', N'HUB.HUBOpportunities', N'ExpectedFrameworkAmount'),
    (N'MUD-90', N'colunas do Framework Agreement', N'HUB.HUBOpportunities', N'FrameworkStartDate'),
    (N'MUD-90', N'colunas do Framework Agreement', N'HUB.HUBOpportunities', N'FrameworkEndDate'),
    (N'MUD-90', N'colunas do Framework Agreement', N'HUB.HUBOpportunities', N'FrameworkParentOpportunity'),
    (N'MUD-91', N'colunas de Recurring (anos e valores) e Competidor', N'HUB.HUBOpportunities', N'RecurringAnos'),
    (N'MUD-91', N'colunas de Recurring (anos e valores) e Competidor', N'HUB.HUBOpportunities', N'RecurringValoresJson'),
    (N'MUD-91', N'colunas de Recurring (anos e valores) e Competidor', N'HUB.HUBOpportunities', N'Competidor'),
    (N'MUD-92', N'coluna AccessType na split', N'HUB.HUBOpportunitySplit', N'AccessType');

DECLARE @Lst TABLE (Script NVARCHAR(20), NomeInterno NVARCHAR(200), Esperado INT, Descricao NVARCHAR(200));
INSERT INTO @Lst VALUES
    (N'04', N'Business', 4, NULL),
    (N'04', N'TipoDocumento', 3, NULL),
    (N'MUD-98', N'TipoRequisicao', 6, NULL),
    (N'MUD-03', N'ClientServiceLevel1', 4, N'(Taxonomia FY27)'),
    (N'MUD-03', N'ClientServiceLevel2', 16, N'(Taxonomia FY27)'),
    (N'MUD-03', N'ClientServiceLevel3', 45, N'(Taxonomia FY27)'),
    (N'MUD-03', N'ClientServiceLevel4', 118, N'(Taxonomia FY27)'),
    (N'MUD-03', N'LocalClientServiceLevel', 710, N'(Taxonomia FY27)'),
    (N'MUD-24', N'UtilizarDrmsExistente', 2, NULL),
    (N'MUD-85', N'StatusBck', 6, NULL),
    (N'MUD-87', N'StatusDesc', 6, NULL), (N'MUD-87', N'StatusSrm', 6, NULL), (N'MUD-87', N'StatusDccs', 7, NULL),
    (N'MUD-87', N'StatusPmr', 6, NULL), (N'MUD-87', N'StatusDrms', 12, NULL), (N'MUD-87', N'StatusProposta', 5, NULL),
    (N'MUD-87', N'StatusPaf', 6, NULL), (N'MUD-87', N'StatusEngagement', 6, NULL);

IF OBJECT_ID('tempdb..#Tem') IS NOT NULL DROP TABLE #Tem;
CREATE TABLE #Tem (Script NVARCHAR(20), Descricao NVARCHAR(200), Esperado INT, Encontrado INT);
DECLARE @UrlsTela NVARCHAR(MAX) = N'N''/FormularioSolicitacao'', N''/FormularioSolicitacao/Index'', N''/FormularioSolicitacao/Novo'', N''/FormularioSolicitacao/Editar/{id}'',
    N''/FormularioSolicitacao/Detalhes/{id}'', N''/FormularioSolicitacao/Listar'', N''/FormularioSolicitacao/Resumo'', N''/FormularioSolicitacao/Obter/{id}'',
    N''/FormularioSolicitacao/SalvarRascunho'', N''/FormularioSolicitacao/Submeter'', N''/FormularioSolicitacao/Excluir/{id}'', N''/FormularioSolicitacao/Opcoes'',
    N''/FormularioSolicitacao/ServiceLines3'', N''/FormularioSolicitacao/ServiceLines4'', N''/FormularioSolicitacao/BuscarPessoas''';

INSERT INTO #Tem
SELECT N'01', N'tabelas base do HUB', 6, COUNT(OBJECT_ID(t.n)) FROM (VALUES (N'HUB.HUBOpportunities'), (N'HUB.HUBOpportunitySplit'), (N'HUB.ERSOpcoesEscolha'),
    (N'HUB.ServiceLineL3'), (N'HUB.ServiceLineL4'), (N'HUB.ServiceLineL5')) t (n)
UNION ALL SELECT N'02', N'função HUB.fn_GetOpportunitiesByUserAccess', 1, COUNT(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess'))
UNION ALL SELECT N'MUD-45', N'tabelas HUBOpportunityAnexo e HUBOpportunityAnexoCategoria', 2,
    COUNT(OBJECT_ID(t.n)) FROM (VALUES (N'HUB.HUBOpportunityAnexo'), (N'HUB.HUBOpportunityAnexoCategoria')) t (n)
UNION ALL SELECT N'MUD-55', N'restrições CK_HUBOpportunitySplit_*Json', 4, COUNT(*) FROM sys.check_constraints WHERE name LIKE N'CK[_]HUBOpportunitySplit[_]%Json'
UNION ALL SELECT N'MUD-75', N'restrições CK_HUBOpportunities_*AdicionaisJson', 2, COUNT(*) FROM sys.check_constraints WHERE name LIKE N'CK[_]HUBOpportunities[_]%AdicionaisJson'
UNION ALL SELECT N'MUD-89', N'restrição CK_HUBOpportunities_BillingArrangementJson', 1, COUNT(*) FROM sys.check_constraints WHERE name = N'CK_HUBOpportunities_BillingArrangementJson'
UNION ALL SELECT N'MUD-91', N'restrição CK_HUBOpportunities_RecurringValoresJson', 1, COUNT(*) FROM sys.check_constraints WHERE name = N'CK_HUBOpportunities_RecurringValoresJson'
UNION ALL SELECT N'MUD-93', N'tabela HUBOpportunityAnexoConteudo (conteúdo dos anexos)', 1, COUNT(OBJECT_ID(N'HUB.HUBOpportunityAnexoConteudo'))
UNION ALL SELECT N'MUD-95', N'colunas da aba Independência', 4, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name IN (N'CondicoesIndependencia', N'ClienteConstaDesc', N'NomeLcsp', N'LinkSrm')
UNION ALL SELECT N'MUD-96', N'coluna AnalistaDrms', 1, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name = N'AnalistaDrms'
UNION ALL SELECT N'MUD-97', N'colunas da aba Orçamento', 3, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name IN (N'NumeroEngagementCriado', N'ReembolsoDespesas', N'ReservadoTextoOrcamento')
UNION ALL SELECT N'MUD-98', N'colunas dos dados da solicitação', 5, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name IN (N'StatusCriacaoOportunidade', N'NumeroEngagementPai', N'NumeroEngagementAditivo', N'OportunidadeJaCriada', N'ValorAnualRecorrente')
UNION ALL SELECT N'MUD-99', N'tabela HUBOpportunityComentario', 1, COUNT(OBJECT_ID(N'HUB.HUBOpportunityComentario'))
UNION ALL SELECT N'MUD-101', N'tabela HUBOpportunityTeamMember', 1, COUNT(OBJECT_ID(N'HUB.HUBOpportunityTeamMember'))
UNION ALL SELECT N'MUD-102', N'coluna ValidacaoDrmsHub', 1, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name = N'ValidacaoDrmsHub'
UNION ALL SELECT N'MUD-105', N'coluna StatusAtendimento', 1, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name = N'StatusAtendimento'
UNION ALL SELECT N'MUD-106', N'colunas do analista responsável', 2, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name IN (N'AnalistaAtendimentoNome', N'AnalistaAtendimentoEmail')
UNION ALL SELECT N'MUD-108', N'função de acesso com Team Member', 1, CASE WHEN OBJECT_DEFINITION(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess')) LIKE N'%HUBOpportunityTeamMember%' THEN 1 ELSE 0 END
UNION ALL SELECT N'MUD-109', N'coluna StatusTextoBck', 1, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name = N'StatusTextoBck'
UNION ALL SELECT N'MUD-110', N'colunas da Reavaliação do DRMS', 2, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name IN (N'AberturaNovoEngagement', N'NumeroEngagementOrigem')
UNION ALL SELECT N'MUD-112', N'ClienteId, Pesquisa QSA e anexo não aplicável', 3, (SELECT COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name = N'ClienteId')
    + COUNT(OBJECT_ID(N'HUB.HUBOpportunityPesquisaQsa')) + COUNT(OBJECT_ID(N'HUB.HUBOpportunityAnexoNaoAplicavel'))
UNION ALL SELECT N'MUD-114', N'colunas da rodada 12/11 (status texto, Independência e DRMS)', 8, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name IN (N'StatusTextoIndependencia', N'StatusTextoRisco', N'StatusTextoOrcamento', N'DescricaoOportunidadePt', N'IdSrm', N'AcaoASerTomada', N'LinkDccs', N'ComentarioValidacaoDrms')
UNION ALL SELECT N'MUD-121', N'colunas de Basic Information conforme a Source of Opportunity', 4, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name IN (N'AlliancePartner', N'ReferralSourceCategory', N'PrimaryReferralSource', N'PrimaryReferralSourceContact')
UNION ALL SELECT N'MUD-123', N'coluna DccsExistente', 1, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name = N'DccsExistente'
UNION ALL SELECT N'MUD-124', N'colunas de Pricing e Orals do Get to Green', 13, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND (name LIKE N'PricingQ_' OR name LIKE N'OralsQ_')
UNION ALL SELECT N'MUD-125', N'função de acesso com o Responsável Hub', 1, CASE WHEN OBJECT_DEFINITION(OBJECT_ID(N'HUB.fn_GetOpportunitiesByUserAccess')) LIKE N'%AnalistaAtendimentoEmail%' THEN 1 ELSE 0 END
UNION ALL SELECT N'MUD-128', N'coluna GupInformada', 1, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name = N'GupInformada'
UNION ALL SELECT N'MUD-129', N'colunas da confirmação do KYC-BCK e do Case continuance', 3, COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N'HUB.HUBOpportunities') AND name IN (N'ConfirmacaoEnvolvidosBck', N'CaseContinuanceDrms', N'NumeroDrmsAnterior');

/* MUD-111: lista do Vínculo do DRMS com Vinculado; depois da MUD-120 a lista volta a Aprovado e conta como aplicada */
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-111'', N''lista do Vínculo do DRMS com Vinculado (ou MUD-120)'', 1,
            CASE WHEN EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''ValidacaoDrmsHub'' AND Opcao = N''Vinculado'')
                   OR (EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''ValidacaoDrmsHub'' AND Opcao = N''Aprovado'')
                       AND NOT EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''ValidacaoDrmsHub'' AND Opcao = N''Pendente'')) THEN 1 ELSE 0 END');
ELSE
    INSERT INTO #Tem VALUES (N'MUD-111', N'lista do Vínculo do DRMS com Vinculado (ou MUD-120)', 1, 0);

/* MUD-120: lista da Validação do HUB só com Aprovado e Reprovado (sem Pendente e sem Vinculado) */
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-120'', N''lista da Validação do HUB (Aprovado e Reprovado)'', 2,
            CASE WHEN EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''ValidacaoDrmsHub'' AND Opcao IN (N''Pendente'', N''Vinculado'')) THEN 0
                 ELSE (SELECT COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''ValidacaoDrmsHub'' AND Opcao IN (N''Aprovado'', N''Reprovado'')) END');
ELSE
    INSERT INTO #Tem VALUES (N'MUD-120', N'lista da Validação do HUB (Aprovado e Reprovado)', 2, 0);

/* MUD-115: lista Tags com as 22 opções */
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-115'', N''lista Tags (opções)'', 22, (SELECT COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''Tags'')');
ELSE
    INSERT INTO #Tem VALUES (N'MUD-115', N'lista Tags (opções)', 22, 0);

/* MUD-119: lista IMO_SGO com as 7 opções de 15/11 */
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-119'', N''lista IMO_SGO (opções)'', 7, (SELECT COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''IMO_SGO'')');
ELSE
    INSERT INTO #Tem VALUES (N'MUD-119', N'lista IMO_SGO (opções)', 7, 0);

/* MUD-123: lista DccsExistente com Sim e Não */
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-123'', N''lista DccsExistente (Sim e Não)'', 2, (SELECT COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''DccsExistente'' AND Opcao IN (N''Sim'', N''Não''))');
ELSE
    INSERT INTO #Tem VALUES (N'MUD-123', N'lista DccsExistente (Sim e Não)', 2, 0);

/* MUD-126: IMO_SGO com a opção None e sem one */
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-126'', N''lista IMO_SGO com None e sem one'', 1, CASE WHEN EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''IMO_SGO'' AND Opcao = N''None'' COLLATE Latin1_General_CS_AS) AND NOT EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''IMO_SGO'' AND Opcao = N''one'' COLLATE Latin1_General_CS_AS) THEN 1 ELSE 0 END');
ELSE
    INSERT INTO #Tem VALUES (N'MUD-126', N'lista IMO_SGO com None e sem one', 1, 0);

/* MUD-130: lista StatusAtendimento com a opção Pendente Engagement Team */
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha', N'U') IS NOT NULL
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-130'', N''opção Pendente Engagement Team na lista StatusAtendimento'', 1, (SELECT COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''StatusAtendimento'' AND Opcao = N''Pendente Engagement Team'')');
ELSE
    INSERT INTO #Tem VALUES (N'MUD-130', N'opção Pendente Engagement Team na lista StatusAtendimento', 1, 0);

/* MUD-127: tipo de anexo Calculadora de risco (aba RISCO) */
IF OBJECT_ID(N'HUB.HUBOpportunityAnexoCategoria', N'U') IS NOT NULL
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-127'', N''tipo de anexo Calculadora de risco'', 1, (SELECT COUNT(*) FROM HUB.HUBOpportunityAnexoCategoria WHERE Codigo = N''RSC_CALCULADORA_RISCO'')');
ELSE
    INSERT INTO #Tem VALUES (N'MUD-127', N'tipo de anexo Calculadora de risco', 1, 0);

/* MUD-113: Gerente Suplente com e-mail já incluído no Team Member (a tabela só existe depois da MUD-101) */
IF OBJECT_ID(N'HUB.HUBOpportunityTeamMember', N'U') IS NOT NULL
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-113'', N''Gerente Suplente com e-mail incluído no Team Member'',
            (SELECT COUNT(*) FROM HUB.HUBOpportunities o WHERE o.ExclusaoLogica = 0 AND CHARINDEX(N''@'', o.GerenteSuplente) > 0),
            (SELECT COUNT(*) FROM HUB.HUBOpportunities o WHERE o.ExclusaoLogica = 0 AND CHARINDEX(N''@'', o.GerenteSuplente) > 0
                AND EXISTS (SELECT 1 FROM HUB.HUBOpportunityTeamMember m WHERE m.HUBOpportunityId = o.Id AND m.UsuarioEmail = LTRIM(RTRIM(o.GerenteSuplente))))');
ELSE
    INSERT INTO #Tem VALUES (N'MUD-113', N'Gerente Suplente com e-mail incluído no Team Member', 1, 0);

INSERT INTO #Tem
SELECT c.Script, c.Grupo, COUNT(*), SUM(CASE WHEN COL_LENGTH(c.Tabela, c.Coluna) IS NULL THEN 0 ELSE 1 END)
FROM @Col c GROUP BY c.Script, c.Grupo;

/* 03: as três buscas da tabela de acesso cobertas por algum índice (o 03 não cria índice quando já há um equivalente) */
IF OBJECT_ID(N'Opportunity.OpportunitySecurityAccess') IS NOT NULL
    EXEC (N'INSERT INTO #Tem SELECT N''03'', N''buscas da tabela de acesso cobertas por índice (UserEmail, ServiceProjectName, UserName)'', 3,
            (SELECT COUNT(*) FROM (VALUES (N''UserEmail'', N''ServiceProjectName''), (N''ServiceProjectName'', N''UserEmail''), (N''UserName'', NULL)) n (Chave, Incluida)
       WHERE EXISTS (SELECT 1 FROM sys.indexes i
                     JOIN sys.index_columns k ON k.object_id = i.object_id AND k.index_id = i.index_id AND k.key_ordinal = 1
                     JOIN sys.columns ck ON ck.object_id = k.object_id AND ck.column_id = k.column_id
                     WHERE i.object_id = OBJECT_ID(N''Opportunity.OpportunitySecurityAccess'') AND ck.name = n.Chave
                       AND (n.Incluida IS NULL OR EXISTS (SELECT 1 FROM sys.index_columns x JOIN sys.columns cx ON cx.object_id = x.object_id AND cx.column_id = x.column_id
                                                          WHERE x.object_id = i.object_id AND x.index_id = i.index_id AND cx.name = n.Incluida))));');
ELSE INSERT INTO #Tem VALUES (N'03', N'buscas da tabela de acesso cobertas por índice (UserEmail, ServiceProjectName, UserName)', 3, 0);

/* Contagens que dependem de tabelas que podem não existir: SQL dinâmico só quando a tabela existe */
IF OBJECT_ID(N'HUB.ServiceLineL5') IS NOT NULL
    EXEC (N'INSERT INTO #Tem SELECT N''05'', N''Service Lines L3, L4 e L5 com linhas'', 3,
            (SELECT CASE WHEN EXISTS (SELECT 1 FROM [HUB].[ServiceLineL3]) THEN 1 ELSE 0 END
                  + CASE WHEN EXISTS (SELECT 1 FROM [HUB].[ServiceLineL4]) THEN 1 ELSE 0 END
                  + CASE WHEN EXISTS (SELECT 1 FROM [HUB].[ServiceLineL5]) THEN 1 ELSE 0 END);');
ELSE INSERT INTO #Tem VALUES (N'05', N'Service Lines L3, L4 e L5 com linhas', 3, 0);

IF OBJECT_ID(N'Identity.Permission') IS NOT NULL
BEGIN
    EXEC (N'INSERT INTO #Tem SELECT N''06'', N''URLs da tela (frontend) e menu /FormularioSolicitacao'', 16,
            (SELECT COUNT(DISTINCT [Type] + N''|'' + [Url]) FROM [Identity].[Permission]
              WHERE ([Type] = N''frontend'' AND [Url] IN (' + @UrlsTela + N')) OR ([Type] = N''menu'' AND [Url] = N''/FormularioSolicitacao''));');
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-45'', N''URLs /FormularioSolicitacaoAnexos'', 5,
            (SELECT COUNT(DISTINCT [Url]) FROM [Identity].[Permission] WHERE [Type] = N''frontend'' AND [Url] LIKE N''/FormularioSolicitacaoAnexos/%'');');
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-73'', N''URL /FormularioSolicitacaoCliente/Consultar'', 1,
            (SELECT COUNT(DISTINCT [Url]) FROM [Identity].[Permission] WHERE [Type] = N''frontend'' AND [Url] = N''/FormularioSolicitacaoCliente/Consultar'');');
END
ELSE INSERT INTO #Tem VALUES (N'06', N'URLs da tela (frontend) e menu /FormularioSolicitacao', 16, 0),
                             (N'MUD-45', N'URLs /FormularioSolicitacaoAnexos', 5, 0),
                             (N'MUD-73', N'URL /FormularioSolicitacaoCliente/Consultar', 1, 0);

IF OBJECT_ID(N'HUB.HUBOpportunityAnexoCategoria') IS NOT NULL
BEGIN
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-32'', N''tipos de anexo cadastrados'', 5, (SELECT COUNT(*) FROM [HUB].[HUBOpportunityAnexoCategoria] WHERE Codigo LIKE N''BCK[_]%'');');
    EXEC (N'INSERT INTO #Tem SELECT N''MUD-84'', N''tipos de anexo ativos (só BCK e QSA)'', 2, (SELECT COUNT(*) FROM [HUB].[HUBOpportunityAnexoCategoria] WHERE Ativa = 1 AND Codigo LIKE N''BCK[_]%'');');
END
ELSE INSERT INTO #Tem VALUES (N'MUD-32', N'tipos de anexo cadastrados', 5, 0), (N'MUD-84', N'tipos de anexo ativos (só BCK e QSA)', 2, 0);

IF OBJECT_ID('tempdb..#Lst') IS NOT NULL DROP TABLE #Lst;
SELECT * INTO #Lst FROM @Lst;
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha') IS NOT NULL
BEGIN
    EXEC (N'INSERT INTO #Tem SELECT l.Script, N''lista '' + l.NomeInterno + ISNULL(N'' '' + l.Descricao, N''''), l.Esperado,
            (SELECT COUNT(*) FROM [HUB].[ERSOpcoesEscolha] o WHERE o.NomeInterno = l.NomeInterno) FROM #Lst l;');
END
ELSE INSERT INTO #Tem SELECT l.Script, N'lista ' + l.NomeInterno + ISNULL(N' ' + l.Descricao, N''), l.Esperado, 0 FROM #Lst l;

INSERT INTO #Inv (Secao, Item, Detalhe, Valor, Situacao)
SELECT N'01 Resumo por script', Script, Descricao, CAST(Encontrado AS NVARCHAR(10)) + N' de ' + CAST(Esperado AS NVARCHAR(10)),
       CASE WHEN Encontrado = Esperado THEN N'OK' WHEN Encontrado > Esperado THEN N'A MAIS' ELSE N'FALTA' END
FROM #Tem
ORDER BY CASE WHEN Script LIKE N'0%' THEN 0 ELSE 1 END, Script, Descricao;
DROP TABLE #Tem; DROP TABLE #Lst;
IF OBJECT_ID(N'HUB.ERSOpcoesEscolha') IS NOT NULL
    EXEC (N'INSERT INTO #Inv (Secao, Item, Detalhe, Valor, Situacao, Comparavel)
            SELECT N''01 Resumo por script'', N''04'', N''total de linhas em HUB.ERSOpcoesEscolha'', CAST(COUNT(*) AS NVARCHAR(10)), N''INFO'', 0
            FROM [HUB].[ERSOpcoesEscolha];');

/* 02 Objetos do schema HUB (tipo; datas em Info) */
INSERT INTO #Inv (Secao, Item, Valor, Info)
SELECT N'02 Objetos', s.name + N'.' + o.name, o.type_desc,
       N'criado ' + CONVERT(NVARCHAR(16), o.create_date, 120) + N' | alterado ' + CONVERT(NVARCHAR(16), o.modify_date, 120)
FROM sys.objects o JOIN sys.schemas s ON s.schema_id = o.schema_id
WHERE s.name = N'HUB' AND o.type IN (N'U', N'V', N'P', N'FN', N'IF', N'TF', N'TR')
ORDER BY o.name;

/* 02b Objetos fora do HUB que o formulário usa (tabelas de acesso, usuários, perfis e permissões) */
INSERT INTO #Inv (Secao, Item, Valor, Situacao)
SELECT N'02b Objetos usados fora do HUB', t.n, ISNULL((SELECT type_desc FROM sys.objects WHERE object_id = OBJECT_ID(t.n)), N'-'),
       CASE WHEN OBJECT_ID(t.n) IS NULL THEN N'FALTA' ELSE N'OK' END
FROM (VALUES (N'Opportunity.OpportunitySecurityAccess'), (N'Identity.[User]'), (N'Identity.SystemProfile'), (N'Identity.UserSystemProfile'),
             (N'Identity.Permission'), (N'Identity.SystemProfilePermission')) t (n);

/* 02c Fora do HUB alterados nos últimos 40 dias (informativo: ajuda a ver mudanças de outros times) */
INSERT INTO #Inv (Secao, Item, Valor, Info, Comparavel)
SELECT TOP 50 N'02c Fora do HUB alterados (40 dias)', s.name + N'.' + o.name, o.type_desc,
       N'criado ' + CONVERT(NVARCHAR(16), o.create_date, 120) + N' | alterado ' + CONVERT(NVARCHAR(16), o.modify_date, 120), 0
FROM sys.objects o JOIN sys.schemas s ON s.schema_id = o.schema_id
WHERE s.name <> N'HUB' AND o.is_ms_shipped = 0 AND o.type IN (N'U', N'V', N'P', N'FN', N'IF', N'TF') AND o.modify_date >= DATEADD(DAY, -40, GETDATE())
ORDER BY o.modify_date DESC;

/* 03 Colunas das tabelas do HUB (sem a posição: a ordem muda entre ambientes) */
INSERT INTO #Inv (Secao, Item, Detalhe, Valor, Info)
SELECT N'03 Colunas', s.name + N'.' + t.name, c.name,
       TYPE_NAME(c.user_type_id)
       + CASE WHEN TYPE_NAME(c.user_type_id) IN (N'nvarchar', N'nchar') THEN N'(' + CASE WHEN c.max_length = -1 THEN N'max' ELSE CAST(c.max_length / 2 AS NVARCHAR(10)) END + N')'
              WHEN TYPE_NAME(c.user_type_id) IN (N'varchar', N'char', N'varbinary') THEN N'(' + CASE WHEN c.max_length = -1 THEN N'max' ELSE CAST(c.max_length AS NVARCHAR(10)) END + N')'
              WHEN TYPE_NAME(c.user_type_id) IN (N'decimal', N'numeric') THEN N'(' + CAST(c.precision AS NVARCHAR(5)) + N',' + CAST(c.scale AS NVARCHAR(5)) + N')'
              WHEN TYPE_NAME(c.user_type_id) IN (N'datetime2', N'time') THEN N'(' + CAST(c.scale AS NVARCHAR(5)) + N')'
              ELSE N'' END
       + CASE WHEN c.is_nullable = 1 THEN N' NULL' ELSE N' NOT NULL' END
       + CASE WHEN c.is_identity = 1 THEN N' IDENTITY' ELSE N'' END
       + ISNULL(N' DEFAULT ' + dc.definition, N''),
       N'posição ' + CAST(c.column_id AS NVARCHAR(5))
FROM sys.columns c
JOIN sys.tables t ON t.object_id = c.object_id
JOIN sys.schemas s ON s.schema_id = t.schema_id
LEFT JOIN sys.default_constraints dc ON dc.object_id = c.default_object_id
WHERE s.name = N'HUB'
ORDER BY t.name, c.name;

/* 04 Restrições (PK, FK, CHECK, UNIQUE) e gatilhos: chave primária e padrão pelo tipo e colunas (o nome muda entre ambientes) */
INSERT INTO #Inv (Secao, Item, Detalhe, Valor, Info)
SELECT N'04 Restricoes', s.name + N'.' + t.name,
       CASE k.type WHEN N'PK' THEN N'PRIMARY KEY' ELSE k.name END,
       k.type_desc + N' (' + ISNULL(STUFF((SELECT N',' + c.name FROM sys.index_columns ic JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                                    WHERE ic.object_id = k.parent_object_id AND ic.index_id = k.unique_index_id ORDER BY ic.key_ordinal FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, N''), N'') + N')',
       k.name
FROM sys.key_constraints k JOIN sys.tables t ON t.object_id = k.parent_object_id JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE s.name = N'HUB';
INSERT INTO #Inv (Secao, Item, Detalhe, Valor)
SELECT N'04 Restricoes', s.name + N'.' + t.name, f.name,
       N'FOREIGN KEY -> ' + OBJECT_SCHEMA_NAME(f.referenced_object_id) + N'.' + OBJECT_NAME(f.referenced_object_id) + N' ' + f.delete_referential_action_desc
FROM sys.foreign_keys f JOIN sys.tables t ON t.object_id = f.parent_object_id JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE s.name = N'HUB';
INSERT INTO #Inv (Secao, Item, Detalhe, Valor)
SELECT N'04 Restricoes', s.name + N'.' + t.name, cc.name, N'CHECK ' + cc.definition
FROM sys.check_constraints cc JOIN sys.tables t ON t.object_id = cc.parent_object_id JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE s.name = N'HUB';
INSERT INTO #Inv (Secao, Item, Detalhe, Valor)
SELECT N'04 Restricoes', s.name + N'.' + t.name, tr.name, N'TRIGGER'
FROM sys.triggers tr JOIN sys.tables t ON t.object_id = tr.parent_id JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE s.name = N'HUB';

/* 05 Índices do HUB (sem a chave primária, já na seção 04); a cobertura da tabela de acesso está no resumo (03) */
INSERT INTO #Inv (Secao, Item, Detalhe, Valor)
SELECT N'05 Indices', s.name + N'.' + t.name, i.name,
       i.type_desc + CASE WHEN i.is_unique = 1 THEN N' UNIQUE' ELSE N'' END + N' | '
       + ISNULL(STUFF((SELECT N',' + c.name + CASE WHEN ic.is_included_column = 1 THEN N' (inc)' ELSE N'' END
                       FROM sys.index_columns ic JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                       WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
                       ORDER BY ic.is_included_column, ic.key_ordinal, c.name FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, N''), N'')
       + ISNULL(N' | WHERE ' + i.filter_definition, N'')
FROM sys.indexes i JOIN sys.tables t ON t.object_id = i.object_id JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE i.type > 0 AND i.is_primary_key = 0 AND i.is_unique_constraint = 0
  AND s.name = N'HUB'
ORDER BY t.name, i.name;
INSERT INTO #Inv (Secao, Item, Detalhe, Valor, Comparavel)
SELECT N'05b Indices da tabela de acesso', N'Opportunity.OpportunitySecurityAccess', i.name,
       ISNULL(STUFF((SELECT N',' + c.name FROM sys.index_columns ic JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
                     WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id AND ic.is_included_column = 0 ORDER BY ic.key_ordinal FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, N''), N''), 0
FROM sys.indexes i
WHERE i.object_id = OBJECT_ID(N'Opportunity.OpportunitySecurityAccess') AND i.type > 0;

/* 06 Funções, procedures e views do schema HUB */
INSERT INTO #Inv (Secao, Item, Valor)
SELECT N'06 Modulos do HUB', s.name + N'.' + o.name, o.type_desc
FROM sys.objects o JOIN sys.schemas s ON s.schema_id = o.schema_id
WHERE s.name = N'HUB' AND o.type IN (N'P', N'V', N'FN', N'IF', N'TF');
IF NOT EXISTS (SELECT 1 FROM sys.objects o JOIN sys.schemas s ON s.schema_id = o.schema_id WHERE s.name = N'HUB' AND o.type IN (N'P', N'V', N'FN', N'IF', N'TF'))
    INSERT INTO #Inv (Secao, Item, Valor, Situacao) VALUES (N'06 Modulos do HUB', N'(nenhum)', N'-', N'FALTA');

/* 07 Listas: linhas e opções distintas por NomeInterno */
IF COL_LENGTH(N'HUB.ERSOpcoesEscolha', N'OpcaoPai') IS NOT NULL
    EXEC (N'INSERT INTO #Inv (Secao, Item, Info, Valor, Situacao)
            SELECT N''07 Listas'', NomeInterno, N''origem '' + MIN(Lista), CAST(COUNT(*) AS NVARCHAR(10)) + N'' linhas, ''
                   + CAST(COUNT(DISTINCT Opcao + N''|'' + ISNULL(OpcaoPai, N'''')) AS NVARCHAR(10)) + N'' distintas'',
                   CASE WHEN COUNT(*) > COUNT(DISTINCT Opcao + N''|'' + ISNULL(OpcaoPai, N'''')) THEN N''DUPLICADO'' ELSE N'''' END
            FROM [HUB].[ERSOpcoesEscolha] GROUP BY NomeInterno ORDER BY NomeInterno;');

/* 08 Service Lines */
IF OBJECT_ID(N'HUB.ServiceLineL5') IS NOT NULL
BEGIN
    INSERT INTO #Inv (Secao, Item, Valor) SELECT N'08 Service Lines', N'L3', CAST(COUNT(*) AS NVARCHAR(10)) FROM [HUB].[ServiceLineL3];
    INSERT INTO #Inv (Secao, Item, Valor) SELECT N'08 Service Lines', N'L4', CAST(COUNT(*) AS NVARCHAR(10)) FROM [HUB].[ServiceLineL4];
    INSERT INTO #Inv (Secao, Item, Valor) SELECT N'08 Service Lines', N'L5', CAST(COUNT(*) AS NVARCHAR(10)) FROM [HUB].[ServiceLineL5];
    INSERT INTO #Inv (Secao, Item, Valor, Situacao) SELECT N'08 Service Lines', N'L4 sem L3', CAST(COUNT(*) AS NVARCHAR(10)), CASE WHEN COUNT(*) = 0 THEN N'OK' ELSE N'DIVERGE' END
        FROM [HUB].[ServiceLineL4] l4 WHERE NOT EXISTS (SELECT 1 FROM [HUB].[ServiceLineL3] l3 WHERE l3.ServiceLineL3 = l4.ServiceLineL3);
    INSERT INTO #Inv (Secao, Item, Valor, Situacao) SELECT N'08 Service Lines', N'L5 sem L4', CAST(COUNT(*) AS NVARCHAR(10)), CASE WHEN COUNT(*) = 0 THEN N'OK' ELSE N'DIVERGE' END
        FROM [HUB].[ServiceLineL5] l5 WHERE NOT EXISTS (SELECT 1 FROM [HUB].[ServiceLineL4] l4 WHERE l4.ServiceLineL4 = l5.ServiceLineL4);
END

/* 09 Tipos de anexo */
IF COL_LENGTH(N'HUB.HUBOpportunityAnexoCategoria', N'Aba') IS NOT NULL
    EXEC (N'INSERT INTO #Inv (Secao, Item, Detalhe, Valor)
            SELECT N''09 Anexos tipos'', Codigo, Nome, N''Ativa='' + CAST(Ativa AS NVARCHAR(1)) + N'' | Ordem='' + CAST(Ordem AS NVARCHAR(10))
                   + N'' | Aba='' + ISNULL(Aba, N''-'') + N'' | Responsavel='' + ISNULL(Responsavel, N''-'')
            FROM [HUB].[HUBOpportunityAnexoCategoria] ORDER BY Codigo;');
ELSE IF OBJECT_ID(N'HUB.HUBOpportunityAnexoCategoria') IS NOT NULL
    EXEC (N'INSERT INTO #Inv (Secao, Item, Detalhe, Valor)
            SELECT N''09 Anexos tipos'', Codigo, Nome, N''Ativa='' + CAST(Ativa AS NVARCHAR(1)) + N'' | Ordem='' + CAST(Ordem AS NVARCHAR(10))
            FROM [HUB].[HUBOpportunityAnexoCategoria] ORDER BY Codigo;');

/* 10 URLs do formulário: tipo, linhas em Identity.Permission e perfis vinculados (vínculo repetido = DUPLICADO) */
IF OBJECT_ID(N'Identity.Permission') IS NOT NULL AND OBJECT_ID(N'Identity.SystemProfilePermission') IS NOT NULL
BEGIN
    INSERT INTO #Inv (Secao, Item, Detalhe, Valor, Situacao, Info)
    SELECT N'10 URLs', p.[Url], p.[Type],
           CAST(COUNT(DISTINCT p.Id) AS NVARCHAR(10)) + N' permissão(ões), ' + CAST(COUNT(DISTINCT sp.SystemProfileId) AS NVARCHAR(10)) + N' perfil(is)',
           CASE WHEN COUNT(DISTINCT p.Id) > 1 THEN N'DUPLICADO'
                WHEN COUNT(sp.SystemProfileId) > COUNT(DISTINCT sp.SystemProfileId) THEN N'DUPLICADO' ELSE N'' END,
           N'perfis: ' + ISNULL(STUFF((SELECT DISTINCT N',' + CAST(x.SystemProfileId AS NVARCHAR(10)) FROM [Identity].[SystemProfilePermission] x
                                       JOIN [Identity].[Permission] y ON y.Id = x.PermissionId WHERE y.[Url] = p.[Url] AND y.[Type] = p.[Type]
                                       FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, N''), N'-')
    FROM [Identity].[Permission] p
    LEFT JOIN [Identity].[SystemProfilePermission] sp ON sp.PermissionId = p.Id
    WHERE p.[Url] LIKE N'/FormularioSolicitacao%'
    GROUP BY p.[Url], p.[Type]
    ORDER BY p.[Url], p.[Type];
END

/* 11 Solicitações (informativo) */
IF OBJECT_ID(N'HUB.HUBOpportunities') IS NOT NULL
BEGIN
    INSERT INTO #Inv (Secao, Item, Valor, Comparavel)
    SELECT N'11 Solicitacoes', N'status ' + CAST(StatusSolicitacao AS NVARCHAR(5)) + CASE WHEN ExclusaoLogica = 1 THEN N' excluída' ELSE N'' END,
           CAST(COUNT(*) AS NVARCHAR(10)), 0
    FROM [HUB].[HUBOpportunities] GROUP BY StatusSolicitacao, ExclusaoLogica;
    INSERT INTO #Inv (Secao, Item, Valor, Comparavel)
    SELECT N'11 Solicitacoes', N'sem criador', CAST(COUNT(*) AS NVARCHAR(10)), 0 FROM [HUB].[HUBOpportunities] WHERE CriadoPorEmail IS NULL;
    INSERT INTO #Inv (Secao, Item, Valor, Comparavel)
    SELECT N'11 Solicitacoes', N'sem título', CAST(COUNT(*) AS NVARCHAR(10)), 0 FROM [HUB].[HUBOpportunities] WHERE ISNULL(LTRIM(RTRIM(TituloOportunidade)), N'') = N'';
    INSERT INTO #Inv (Secao, Item, Valor, Comparavel)
    SELECT N'11 Solicitacoes', N'título ZZTESTE- (roteiro de teste)', CAST(COUNT(*) AS NVARCHAR(10)), 0 FROM [HUB].[HUBOpportunities] WHERE TituloOportunidade LIKE N'ZZTESTE-%' AND ExclusaoLogica = 0;
    INSERT INTO #Inv (Secao, Item, Valor, Situacao)
    SELECT N'11 Solicitacoes', N'splits sem solicitação', CAST(COUNT(*) AS NVARCHAR(10)), CASE WHEN COUNT(*) = 0 THEN N'OK' ELSE N'DIVERGE' END
    FROM [HUB].[HUBOpportunitySplit] s WHERE NOT EXISTS (SELECT 1 FROM [HUB].[HUBOpportunities] o WHERE o.Id = s.HUBOpportunityId);
    IF COL_LENGTH(N'HUB.HUBOpportunities', N'JupiterOpportunityId') IS NOT NULL
        EXEC (N'INSERT INTO #Inv (Secao, Item, Valor, Situacao, Comparavel)
                SELECT N''11 Solicitacoes'', N''ID da integração repetido (não excluídas)'', CAST(COUNT(*) AS NVARCHAR(10)),
                       CASE WHEN COUNT(*) = 0 THEN N''OK'' ELSE N''DUPLICADO'' END, 0
                FROM (SELECT JupiterOpportunityId FROM [HUB].[HUBOpportunities]
                      WHERE ExclusaoLogica = 0 AND ISNULL(LTRIM(RTRIM(JupiterOpportunityId)), N'''') <> N''''
                      GROUP BY JupiterOpportunityId HAVING COUNT(*) > 1) x;');
END

SELECT Secao, Item, Detalhe, Valor, Situacao, Info,
       CASE WHEN Comparavel = 1 THEN N'##' ELSE N'#i' END + Secao + N' | ' + ISNULL(Item, N'') + N' | ' + ISNULL(Detalhe, N'') + N' | ' + ISNULL(Valor, N'') + N' | ' + ISNULL(Situacao, N'') AS Linha
FROM #Inv ORDER BY Ordem;
DROP TABLE #Inv;
