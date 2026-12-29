-- =====================================================================================
-- HUB CVE - Conferência única do pacote de banco (somente leitura: não grava nada).
-- Rodar ANTES do primeiro script e DEPOIS do último, cada vez em janela nova do SSMS, e guardar as grades
-- (botão direito > Save Results As). Roda também num banco sem nenhum script do formulário.
-- Grade 1: pré-requisitos. Grade 2: situação de cada script (01 ao 57). Grade 3: caminho a seguir.
-- Grade 4: contagens para comparar antes e depois, com o esperado depois do 57. Grade 5: Validação do HUB (DRMS existente).
-- Nível de compatibilidade 120.
-- =====================================================================================
SET NOCOUNT ON;

-- Grade 1: pré-requisitos
DECLARE @Pre TABLE ([Ordem] INT, [Item] NVARCHAR(120), [Valor] NVARCHAR(400), [Situacao] NVARCHAR(20));
DECLARE @versao NVARCHAR(40) = CAST(SERVERPROPERTY('ProductVersion') AS NVARCHAR(40));
DECLARE @nivel INT = (SELECT [compatibility_level] FROM sys.databases WHERE [name] = DB_NAME());
INSERT INTO @Pre VALUES
    (1, N'Banco', DB_NAME(), N'-'),
    (2, N'Versão do SQL Server', @versao, CASE WHEN TRY_CAST(PARSENAME(@versao, 4) AS INT) >= 12 THEN N'OK' ELSE N'ATENÇÃO' END),
    (3, N'Nível de compatibilidade', CAST(@nivel AS NVARCHAR(10)), CASE WHEN @nivel >= 120 THEN N'OK' ELSE N'ATENÇÃO' END),
    (4, N'Quem executa é db_owner (ou sysadmin)', CASE WHEN ISNULL(IS_ROLEMEMBER(N'db_owner'), 0) = 1 OR ISNULL(IS_SRVROLEMEMBER(N'sysadmin'), 0) = 1 THEN N'sim' ELSE N'não' END,
        CASE WHEN ISNULL(IS_ROLEMEMBER(N'db_owner'), 0) = 1 OR ISNULL(IS_SRVROLEMEMBER(N'sysadmin'), 0) = 1 THEN N'OK' ELSE N'ATENÇÃO' END);
INSERT INTO @Pre
SELECT 10 + v.[n], N'Tabela ' + v.[t], CASE WHEN OBJECT_ID(v.[t], N'U') IS NULL THEN N'não existe' ELSE N'existe' END,
       CASE WHEN OBJECT_ID(v.[t], N'U') IS NULL THEN N'ATENÇÃO' ELSE N'OK' END
FROM (VALUES (1, N'Identity.Permission'), (2, N'Identity.SystemProfile'), (3, N'Identity.SystemProfilePermission'),
             (4, N'Identity.UserSystemProfile'), (5, N'Identity.[User]'), (6, N'Opportunity.OpportunitySecurityAccess')) v ([n], [t]);
IF OBJECT_ID(N'Identity.SystemProfile', N'U') IS NOT NULL
    INSERT INTO @Pre EXEC sp_executesql N'
        SELECT 20 + p.[Id], N''Perfil '' + CAST(p.[Id] AS NVARCHAR(5)) + N'' (esperado: '' + p.[Esperado] + N'')'', ISNULL(s.[Name], N''não existe''),
               CASE WHEN s.[Name] LIKE p.[Padrao] THEN N''OK'' ELSE N''ATENÇÃO'' END
        FROM (VALUES (1, N''Administrador'', N''%Admin%''), (2, N''Executivo'', N''%Execut%''), (3, N''Central de Cadastro'', N''%Central%'')) p ([Id], [Esperado], [Padrao])
        LEFT JOIN [Identity].[SystemProfile] s ON s.[Id] = p.[Id];'
IF OBJECT_ID(N'Identity.Permission', N'U') IS NOT NULL
BEGIN
    DECLARE @menu NVARCHAR(400), @chave9 NVARCHAR(400);
    EXEC sp_executesql N'SELECT @m = (SELECT TOP (1) N''chave '' + [Key] + N'': '' + CAST([Description] AS NVARCHAR(200)) FROM [Identity].[Permission] WHERE [Type] = N''menu'' AND [Url] = N''/FormularioSolicitacao'');
        SELECT @c = (SELECT TOP (1) [Url] FROM [Identity].[Permission] WHERE [Type] = N''menu'' AND [Key] = N''9'');',
        N'@m NVARCHAR(400) OUTPUT, @c NVARCHAR(400) OUTPUT', @menu OUTPUT, @chave9 OUTPUT;
    INSERT INTO @Pre VALUES (30, N'Menu /FormularioSolicitacao', ISNULL(@menu, N'não existe: o 06 cria com @MenuKey'),
        CASE WHEN @menu IS NOT NULL OR @chave9 IS NULL THEN N'OK' ELSE N'ATENÇÃO' END);
    IF @menu IS NULL
        INSERT INTO @Pre VALUES (31, N'Chave 9 do menu (padrão do @MenuKey do 06)', ISNULL(N'em uso por ' + @chave9, N'livre'),
            CASE WHEN @chave9 IS NULL THEN N'OK' ELSE N'ATENÇÃO: escolha outra @MenuKey' END);
END
SELECT [Item], [Valor], [Situacao] FROM @Pre ORDER BY [Ordem];

-- Grade 2: situação de cada script (marca de cada um; a guarda só usa OBJECT_ID e COL_LENGTH, o teste só roda se a guarda passar)
DECLARE @S TABLE ([Ordem] INT PRIMARY KEY, [Script] NVARCHAR(80), [Guarda] NVARCHAR(MAX), [Teste] NVARCHAR(MAX), [Aplicado] BIT NULL);
INSERT INTO @S ([Ordem], [Script], [Guarda], [Teste]) VALUES
    (1, N'01 schema e tabelas', N'OBJECT_ID(N''HUB.HUBOpportunities'') IS NOT NULL AND OBJECT_ID(N''HUB.HUBOpportunitySplit'') IS NOT NULL AND OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL AND OBJECT_ID(N''HUB.ServiceLineL5'') IS NOT NULL', NULL),
    (2, N'02 função de acesso', N'OBJECT_ID(N''HUB.fn_GetOpportunitiesByUserAccess'') IS NOT NULL', NULL),
    (3, N'03 índices de acesso', N'OBJECT_ID(N''Opportunity.OpportunitySecurityAccess'') IS NOT NULL', N'EXISTS (SELECT 1 FROM sys.indexes i JOIN sys.index_columns k ON k.object_id = i.object_id AND k.index_id = i.index_id AND k.key_ordinal = 1 JOIN sys.columns c ON c.object_id = k.object_id AND c.column_id = k.column_id WHERE i.object_id = OBJECT_ID(N''Opportunity.OpportunitySecurityAccess'') AND c.name = N''UserEmail'' AND EXISTS (SELECT 1 FROM sys.index_columns x JOIN sys.columns cx ON cx.object_id = x.object_id AND cx.column_id = x.column_id WHERE x.object_id = i.object_id AND x.index_id = i.index_id AND cx.name = N''ServiceProjectName'')) AND EXISTS (SELECT 1 FROM sys.indexes i JOIN sys.index_columns k ON k.object_id = i.object_id AND k.index_id = i.index_id AND k.key_ordinal = 1 JOIN sys.columns c ON c.object_id = k.object_id AND c.column_id = k.column_id WHERE i.object_id = OBJECT_ID(N''Opportunity.OpportunitySecurityAccess'') AND c.name = N''ServiceProjectName'' AND EXISTS (SELECT 1 FROM sys.index_columns x JOIN sys.columns cx ON cx.object_id = x.object_id AND cx.column_id = x.column_id WHERE x.object_id = i.object_id AND x.index_id = i.index_id AND cx.name = N''UserEmail'')) AND EXISTS (SELECT 1 FROM sys.indexes i JOIN sys.index_columns k ON k.object_id = i.object_id AND k.index_id = i.index_id AND k.key_ordinal = 1 JOIN sys.columns c ON c.object_id = k.object_id AND c.column_id = k.column_id WHERE i.object_id = OBJECT_ID(N''Opportunity.OpportunitySecurityAccess'') AND c.name = N''UserName'')'),
    (4, N'04 listas', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''StageName'') AND EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''UtilizarDrmsExistente'')'),
    (5, N'05 service lines', N'OBJECT_ID(N''HUB.ServiceLineL5'') IS NOT NULL', N'EXISTS (SELECT 1 FROM HUB.ServiceLineL5)'),
    (6, N'06 permissões e menu', N'OBJECT_ID(N''Identity.Permission'') IS NOT NULL AND OBJECT_ID(N''Identity.SystemProfilePermission'') IS NOT NULL', N'EXISTS (SELECT 1 FROM [Identity].[Permission] p JOIN [Identity].[SystemProfilePermission] spp ON spp.PermissionId = p.Id WHERE p.[Type] = N''menu'' AND p.[Url] = N''/FormularioSolicitacao'')'),
    (7, N'07 MUD-55 coleções da split', N'COL_LENGTH(N''HUB.HUBOpportunitySplit'', N''AssetJson'') IS NOT NULL', NULL),
    (8, N'08 MUD-24 DRMS existente', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''UtilizarDrmsExistente'') IS NOT NULL', NULL),
    (9, N'09 MUD-73 consulta de cliente', N'OBJECT_ID(N''Identity.Permission'') IS NOT NULL AND OBJECT_ID(N''Identity.SystemProfilePermission'') IS NOT NULL', N'EXISTS (SELECT 1 FROM [Identity].[Permission] p JOIN [Identity].[SystemProfilePermission] spp ON spp.PermissionId = p.Id WHERE p.[Url] = N''/FormularioSolicitacaoCliente/Consultar'')'),
    (10, N'10 MUD-45 tabelas de anexos', N'OBJECT_ID(N''HUB.HUBOpportunityAnexo'') IS NOT NULL', NULL),
    (11, N'11 MUD-32 tipos de anexo', N'COL_LENGTH(N''HUB.HUBOpportunityAnexoCategoria'', N''Aba'') IS NOT NULL', NULL),
    (12, N'12 MUD-84 só BCK e QSA', N'COL_LENGTH(N''HUB.HUBOpportunityAnexoCategoria'', N''Ativa'') IS NOT NULL', N'EXISTS (SELECT 1 FROM HUB.HUBOpportunityAnexoCategoria WHERE Codigo = N''BCK_SRM_APROVADO'' AND Ativa = 0)'),
    (13, N'13 MUD-85 status do BCK', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''StatusBck'') IS NOT NULL', NULL),
    (14, N'14 MUD-75 coleções do KYC', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''PesquisasAdicionaisJson'') IS NOT NULL', NULL),
    (15, N'15 MUD-03 taxonomia FY27', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'(SELECT COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''LocalClientServiceLevel'') = 710'),
    (16, N'16 MUD-87 status das abas', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''StatusEngagement'') IS NOT NULL AND COL_LENGTH(N''HUB.HUBOpportunities'', N''JupiterOpportunityId'') IS NOT NULL', NULL),
    (17, N'17 MUD-88 auditoria dos responsáveis', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''ResponsavelCSCAlteradoEm'') IS NOT NULL', NULL),
    (18, N'18 MUD-89 Basic Information', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''MotivoEncerramento'') IS NOT NULL', NULL),
    (19, N'19 MUD-90 Framework Agreement', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''FrameworkParentOpportunity'') IS NOT NULL', NULL),
    (20, N'20 MUD-91 Recurring e Competidor', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''RecurringAnos'') IS NOT NULL', NULL),
    (21, N'21 MUD-92 Access Type', N'COL_LENGTH(N''HUB.HUBOpportunitySplit'', N''AccessType'') IS NOT NULL', NULL),
    (22, N'22 MUD-93 conteúdo dos anexos', N'OBJECT_ID(N''HUB.HUBOpportunityAnexoConteudo'') IS NOT NULL', NULL),
    (23, N'23 MUD-95 Independência', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''CondicoesIndependencia'') IS NOT NULL', NULL),
    (24, N'24 MUD-96 Riscos', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''AnalistaDrms'') IS NOT NULL', NULL),
    (25, N'25 MUD-97 Orçamento', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''NumeroEngagementCriado'') IS NOT NULL', NULL),
    (26, N'26 MUD-98 dados da solicitação', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''StatusCriacaoOportunidade'') IS NOT NULL', NULL),
    (27, N'27 MUD-99 comentários', N'OBJECT_ID(N''HUB.HUBOpportunityComentario'') IS NOT NULL', NULL),
    (28, N'28 MUD-100 rotas de comentários', N'OBJECT_ID(N''Identity.Permission'') IS NOT NULL', N'EXISTS (SELECT 1 FROM [Identity].[Permission] WHERE [Url] LIKE N''/FormularioSolicitacaoComentarios/%'')'),
    (29, N'29 MUD-101 Team Member', N'OBJECT_ID(N''HUB.HUBOpportunityTeamMember'') IS NOT NULL', NULL),
    (30, N'30 MUD-102 validação do DRMS', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''ValidacaoDrmsHub'') IS NOT NULL', NULL),
    (31, N'31 MUD-103 listas IMO_SGO e Tags', N'1 = 0', N'1 = 0'),
    (32, N'32 MUD-104 sales credit', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''TeamMemberPapelSalesCredit'' AND Opcao = N''Originator'') AND NOT EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''TeamMemberPapelSalesCredit'' AND Opcao = N''Originator Lead'')'),
    (33, N'33 MUD-105 status da solicitação', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''StatusAtendimento'') IS NOT NULL', NULL),
    (34, N'34 MUD-106 analista responsável', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''AnalistaAtendimentoEmail'') IS NOT NULL', NULL),
    (35, N'35 MUD-107 analistas e exportação', N'OBJECT_ID(N''Identity.Permission'') IS NOT NULL', N'EXISTS (SELECT 1 FROM [Identity].[Permission] WHERE [Url] = N''/FormularioSolicitacao/Exportar'')'),
    (36, N'36 MUD-108 acesso do Team Member', N'OBJECT_ID(N''HUB.fn_GetOpportunitiesByUserAccess'') IS NOT NULL', N'OBJECT_DEFINITION(OBJECT_ID(N''HUB.fn_GetOpportunitiesByUserAccess'')) LIKE N''%HUBOpportunityTeamMember%'''),
    (37, N'37 MUD-109 status em texto do BCK', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''StatusTextoBck'') IS NOT NULL', NULL),
    (38, N'38 MUD-110 reavaliação do DRMS', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''AberturaNovoEngagement'') IS NOT NULL', NULL),
    (39, N'39 MUD-111 vínculo do DRMS', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''ValidacaoDrmsHub'' AND Opcao = N''Vinculado'') OR (EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''ValidacaoDrmsHub'' AND Opcao = N''Aprovado'') AND NOT EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''ValidacaoDrmsHub'' AND Opcao = N''Pendente''))'),
    (40, N'40 MUD-112 KYC: QSA e GUP', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''ClienteId'') IS NOT NULL AND OBJECT_ID(N''HUB.HUBOpportunityPesquisaQsa'') IS NOT NULL', NULL),
    (41, N'41 MUD-113 suplente vira Team Member', N'1 = 0', N'1 = 0'),
    (42, N'42 MUD-114 campos de 12/11', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''LinkDccs'') IS NOT NULL AND COL_LENGTH(N''HUB.HUBOpportunities'', N''ComentarioValidacaoDrms'') IS NOT NULL', NULL),
    (43, N'43 MUD-115 lista Tags', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'(SELECT COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''Tags'') >= 22'),
    (44, N'44 MUD-116 carga de usuários 13/11', N'OBJECT_ID(N''HUB.CargaUsuarioMUD116'') IS NOT NULL', NULL),
    (45, N'45 MUD-117 menu Hub - Solicitação', N'OBJECT_ID(N''Identity.Permission'') IS NOT NULL', N'EXISTS (SELECT 1 FROM [Identity].[Permission] WHERE [Type] = N''menu'' AND [Url] = N''/FormularioSolicitacao'') AND NOT EXISTS (SELECT 1 FROM [Identity].[Permission] WHERE [Type] = N''menu'' AND [Url] = N''/FormularioSolicitacao'' AND CAST([Description] AS NVARCHAR(200)) = N''HUB Oportunidades'')'),
    (46, N'46 MUD-118 carga de usuários 15/11', N'OBJECT_ID(N''HUB.CargaUsuarioMUD118'') IS NOT NULL', NULL),
    (47, N'47 MUD-119 lista IMO_SGO', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'(SELECT COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''IMO_SGO'') >= 7'),
    (48, N'48 MUD-120 Validação do HUB', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''ValidacaoDrmsHub'' AND Opcao = N''Aprovado'') AND NOT EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''ValidacaoDrmsHub'' AND Opcao IN (N''Pendente'', N''Vinculado''))'),
    (49, N'49 MUD-121 campos da Source of Opportunity', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''AlliancePartner'') IS NOT NULL', NULL),
    (50, N'50 MUD-123 DCCS existente?', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''DccsExistente'') IS NOT NULL', N'(SELECT COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''DccsExistente'') >= 2'),
    (51, N'51 MUD-124 Get to Green Pricing e Orals', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''PricingQ1'') IS NOT NULL AND COL_LENGTH(N''HUB.HUBOpportunities'', N''OralsQ6'') IS NOT NULL', NULL),
    (52, N'52 MUD-125 acesso do Responsável Hub', N'OBJECT_ID(N''HUB.fn_GetOpportunitiesByUserAccess'') IS NOT NULL', N'OBJECT_DEFINITION(OBJECT_ID(N''HUB.fn_GetOpportunitiesByUserAccess'')) LIKE N''%AnalistaAtendimentoEmail%'' AND OBJECT_DEFINITION(OBJECT_ID(N''HUB.fn_GetOpportunitiesByUserAccess'')) LIKE N''%O.CriadoPorEmail = @Usuario%'''),
    (53, N'53 MUD-126 IMO/SGO None', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''IMO_SGO'') AND NOT EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''IMO_SGO'' AND Opcao = N''one'' COLLATE Latin1_General_CS_AS) AND EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''IMO_SGO'' AND Opcao = N''None'' COLLATE Latin1_General_CS_AS)'),
    (54, N'54 MUD-127 anexo Calculadora de risco', N'OBJECT_ID(N''HUB.HUBOpportunityAnexoCategoria'') IS NOT NULL', N'EXISTS (SELECT 1 FROM HUB.HUBOpportunityAnexoCategoria WHERE Codigo = N''RSC_CALCULADORA_RISCO'')'),
    (55, N'55 MUD-128 GUP informada', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''GupInformada'') IS NOT NULL', NULL),
    (57, N'57 MUD-130 status Pendente Engagement Team', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'EXISTS (SELECT 1 FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''StatusAtendimento'' AND Opcao = N''Pendente Engagement Team'')'),
    (56, N'56 MUD-129 confirmação do KYC-BCK e Case continuance', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''ConfirmacaoEnvolvidosBck'') IS NOT NULL AND COL_LENGTH(N''HUB.HUBOpportunities'', N''CaseContinuanceDrms'') IS NOT NULL AND COL_LENGTH(N''HUB.HUBOpportunities'', N''NumeroDrmsAnterior'') IS NOT NULL', NULL);

DECLARE @o INT = 1, @g NVARCHAR(MAX), @t NVARCHAR(MAX), @ok BIT, @sqlg NVARCHAR(MAX), @sqlt NVARCHAR(MAX);
WHILE @o <= 57
BEGIN
    SELECT @g = [Guarda], @t = [Teste] FROM @S WHERE [Ordem] = @o;
    SET @ok = NULL;
    SET @sqlg = N'SET @r = CASE WHEN ' + @g + N' THEN 1 ELSE 0 END;';
    EXEC sp_executesql @sqlg, N'@r BIT OUTPUT', @ok OUTPUT;
    IF @ok = 1 AND @t IS NOT NULL
    BEGIN
        SET @sqlt = N'SET @r = CASE WHEN ' + @t + N' THEN 1 ELSE 0 END;';
        EXEC sp_executesql @sqlt, N'@r BIT OUTPUT', @ok OUTPUT;
    END
    UPDATE @S SET [Aplicado] = CASE WHEN @g = N'1 = 0' THEN NULL ELSE @ok END WHERE [Ordem] = @o;
    SET @o = @o + 1;
END
SELECT [Script], CASE WHEN [Aplicado] IS NULL THEN N'sem marca própria (dados ou carga condicional)' WHEN [Aplicado] = 1 THEN N'aplicado' ELSE N'falta' END AS [Situacao]
FROM @S ORDER BY [Ordem];

-- Grade 3: caminho a seguir. Lista exatamente o que falta; o 31 e o 41 (sem marca própria; rodar de novo não muda nada) entram
-- quando falta o script de antes ou o de depois deles.
UPDATE s SET [Aplicado] = 0 FROM @S s
WHERE s.[Aplicado] IS NULL AND EXISTS (SELECT 1 FROM @S v WHERE v.[Ordem] IN (s.[Ordem] - 1, s.[Ordem] + 1) AND v.[Aplicado] = 0);
DECLARE @faltam NVARCHAR(400) = N'';
SELECT @faltam = @faltam + CASE WHEN @faltam = N'' THEN N'' ELSE N', ' END + RIGHT(N'0' + CAST([Ordem] AS NVARCHAR(3)), 2)
FROM @S WHERE [Aplicado] = 0 ORDER BY [Ordem];
DECLARE @qtdFalta INT = (SELECT COUNT(*) FROM @S WHERE [Aplicado] = 0),
        @falta1a25 INT = (SELECT COUNT(*) FROM @S WHERE [Ordem] <= 25 AND [Aplicado] = 0),
        @falta26a57 INT = (SELECT COUNT(*) FROM @S WHERE [Ordem] >= 26 AND [Aplicado] = 0),
        @falta45a57 INT = (SELECT COUNT(*) FROM @S WHERE [Ordem] >= 45 AND [Aplicado] = 0),
        @falta50a57 INT = (SELECT COUNT(*) FROM @S WHERE [Ordem] >= 50 AND [Aplicado] = 0),
        @falta53a57 INT = (SELECT COUNT(*) FROM @S WHERE [Ordem] >= 53 AND [Aplicado] = 0),
        @falta56a57 INT = (SELECT COUNT(*) FROM @S WHERE [Ordem] >= 56 AND [Aplicado] = 0),
        @falta57 INT = (SELECT COUNT(*) FROM @S WHERE [Ordem] = 57 AND [Aplicado] = 0);
SELECT CASE
    WHEN (SELECT [Aplicado] FROM @S WHERE [Ordem] = 1) = 0 THEN N'Ambiente sem o formulário: rodar do 01 ao 57 (ajuste @MenuKey e @Perfis do 06 antes).'
    WHEN @qtdFalta = 0 THEN N'Todos os scripts estão aplicados. Rodar de novo não muda nada.'
    WHEN @qtdFalta = 1 AND @falta57 = 1 THEN N'Como o DEV e QA/HML com o pacote de 25/11 (01 a 56 aplicados): rodar só o 57.'
    WHEN @qtdFalta = 2 AND @falta56a57 = 2 THEN N'Como QA/HML com o pacote de 24/11 (01 a 55 aplicados): rodar o 56 e o 57.'
    WHEN @qtdFalta = 5 AND @falta53a57 = 5 THEN N'Como QA/HML antes do pacote de 24/11 (01 a 52 aplicados): rodar do 53 ao 57.'
    WHEN @qtdFalta = 8 AND @falta50a57 = 8 THEN N'Como QA/HML e o DEV antes de 18/11 (01 a 49 aplicados): rodar do 50 ao 57.'
    WHEN @falta1a25 = 0 AND @falta26a57 = 32 THEN N'Como QA/HML antes de 16/11 (01 a 25 aplicados): rodar do 26 ao 57. Não rodar de novo o 04 e o 06.'
    WHEN @qtdFalta = 13 AND @falta45a57 = 13 THEN N'Como o DEV antes de 16/11 (até o 44): rodar do 45 ao 57.'
    ELSE N'Rodar, em ordem, só estes (os demais já estão aplicados): ' + @faltam + N'.'
    END AS [Caminho];

-- Grade 4: contagens (comparar antes e depois)
DECLARE @C TABLE ([Ordem] INT, [Item] NVARCHAR(120), [Qtd] INT NULL, [EsperadoDepois] NVARCHAR(120));
DECLARE @n INT;
DECLARE @Itens TABLE ([Ordem] INT, [Item] NVARCHAR(120), [Guarda] NVARCHAR(MAX), [Consulta] NVARCHAR(MAX), [Esperado] NVARCHAR(120));
INSERT INTO @Itens VALUES
    (1, N'solicitações', N'OBJECT_ID(N''HUB.HUBOpportunities'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.HUBOpportunities', N'igual a antes'),
    (2, N'solicitações submetidas', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''StatusSolicitacao'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.HUBOpportunities WHERE StatusSolicitacao = 2', N'igual a antes'),
    (3, N'splits', N'OBJECT_ID(N''HUB.HUBOpportunitySplit'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.HUBOpportunitySplit', N'igual a antes'),
    (4, N'usuários (todos)', N'OBJECT_ID(N''Identity.[User]'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM [Identity].[User]', N'antes + incluídos pelas cargas (grades do 44 e do 46)'),
    (5, N'perfis de usuário (todos)', N'OBJECT_ID(N''Identity.UserSystemProfile'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM [Identity].[UserSystemProfile]', N'antes + incluídos pelas cargas'),
    (6, N'URLs do formulário (frontend e menu)', N'OBJECT_ID(N''Identity.Permission'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM [Identity].[Permission] WHERE [Url] LIKE N''/FormularioSolicitacao%''', N'antes + as que faltavam'),
    (7, N'team members', N'OBJECT_ID(N''HUB.HUBOpportunityTeamMember'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.HUBOpportunityTeamMember', N'antes + suplentes migrados (grade do 41)'),
    (8, N'comentários', N'OBJECT_ID(N''HUB.HUBOpportunityComentario'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.HUBOpportunityComentario', N'igual a antes'),
    (9, N'anexos', N'OBJECT_ID(N''HUB.HUBOpportunityAnexo'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.HUBOpportunityAnexo', N'igual a antes'),
    (10, N'colunas de HUB.HUBOpportunities', N'OBJECT_ID(N''HUB.HUBOpportunities'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM sys.columns WHERE object_id = OBJECT_ID(N''HUB.HUBOpportunities'')', N'antes + as que faltavam'),
    (20, N'opções TipoRequisicao', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''TipoRequisicao''', N'6'),
    (21, N'opções StatusCriacaoOportunidade', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''StatusCriacaoOportunidade''', N'6'),
    (22, N'opções StatusAtendimento', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''StatusAtendimento''', N'6'),
    (23, N'opções ValidacaoDrmsHub', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''ValidacaoDrmsHub''', N'2 (Aprovado e Reprovado)'),
    (24, N'opções AberturaNovoEngagement', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''AberturaNovoEngagement''', N'2'),
    (25, N'opções TeamMemberPapelSalesCredit', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''TeamMemberPapelSalesCredit''', N'4'),
    (26, N'opções Tags', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''Tags''', N'22'),
    (27, N'opções IMO_SGO', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''IMO_SGO''', N'7'),
    (28, N'opções LocalClientServiceLevel', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''LocalClientServiceLevel''', N'710'),
    (29, N'opções gCRM_Referral_Source_Category__c', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''gCRM_Referral_Source_Category__c''', N'8'),
    (30, N'menu com o texto Hub - Solicitação', N'OBJECT_ID(N''Identity.Permission'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM [Identity].[Permission] WHERE [Type] = N''menu'' AND [Url] = N''/FormularioSolicitacao'' AND CAST([Description] AS NVARCHAR(200)) = N''Hub - Solicitação''', N'1'),
    (31, N'usuários incluídos pela carga de 13/11 (registro)', N'OBJECT_ID(N''HUB.CargaUsuarioMUD116'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.CargaUsuarioMUD116 WHERE Tipo = N''USUARIO''', N'o que a grade do 44 mostrou'),
    (32, N'usuários incluídos pela carga de 15/11 (registro)', N'OBJECT_ID(N''HUB.CargaUsuarioMUD118'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.CargaUsuarioMUD118 WHERE Tipo = N''USUARIO''', N'o que a grade do 46 mostrou'),
    (33, N'opções DccsExistente', N'OBJECT_ID(N''HUB.ERSOpcoesEscolha'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.ERSOpcoesEscolha WHERE NomeInterno = N''DccsExistente''', N'2 (Sim e Não)'),
    (34, N'solicitações com IMO/SGO one (texto antigo)', N'COL_LENGTH(N''HUB.HUBOpportunities'', N''ImoSgo'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.HUBOpportunities WHERE ImoSgo = N''one'' COLLATE Latin1_General_CS_AS', N'0 (o 53 converte em None)'),
    (35, N'tipos de anexo da aba RISCO ativos', N'COL_LENGTH(N''HUB.HUBOpportunityAnexoCategoria'', N''Aba'') IS NOT NULL', N'SELECT @n = COUNT(*) FROM HUB.HUBOpportunityAnexoCategoria WHERE Aba = N''RISCO'' AND Ativa = 1', N'6 (com a Calculadora de risco do 54)');
DECLARE @i INT = (SELECT MIN([Ordem]) FROM @Itens), @gi NVARCHAR(MAX), @ci NVARCHAR(MAX), @gok BIT, @sg NVARCHAR(MAX);
WHILE @i IS NOT NULL
BEGIN
    SELECT @gi = [Guarda], @ci = [Consulta] FROM @Itens WHERE [Ordem] = @i;
    SET @sg = N'SET @r = CASE WHEN ' + @gi + N' THEN 1 ELSE 0 END;';
    EXEC sp_executesql @sg, N'@r BIT OUTPUT', @gok OUTPUT;
    SET @n = NULL;
    IF @gok = 1 EXEC sp_executesql @ci, N'@n INT OUTPUT', @n OUTPUT;
    INSERT INTO @C SELECT [Ordem], [Item], @n, [Esperado] FROM @Itens WHERE [Ordem] = @i;
    SET @i = (SELECT MIN([Ordem]) FROM @Itens WHERE [Ordem] > @i);
END
SELECT [Item], ISNULL(CAST([Qtd] AS NVARCHAR(20)), N'(não existe)') AS [Qtd], [EsperadoDepois] AS [Esperado depois do 57] FROM @C ORDER BY [Ordem];

-- Grade 5: Validação do HUB nas solicitações com DRMS existente (o 48 converte Vinculado em Aprovado e Pendente em vazio)
IF COL_LENGTH(N'HUB.HUBOpportunities', N'ValidacaoDrmsHub') IS NOT NULL AND COL_LENGTH(N'HUB.HUBOpportunities', N'UtilizarDrmsExistente') IS NOT NULL
    EXEC sp_executesql N'
        SELECT ISNULL(ValidacaoDrmsHub, N''(vazio)'') AS ValidacaoDrmsHub, COUNT(*) AS Solicitacoes,
               SUM(CASE WHEN StatusSolicitacao = 2 THEN 1 ELSE 0 END) AS Submetidas
        FROM HUB.HUBOpportunities
        WHERE UtilizarDrmsExistente = N''Sim'' OR ValidacaoDrmsHub IS NOT NULL
        GROUP BY ValidacaoDrmsHub ORDER BY 1;';
ELSE
    SELECT N'Coluna ValidacaoDrmsHub ainda não existe (criada pelo 30)' AS ValidacaoDrmsHub;
