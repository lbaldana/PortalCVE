SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Pacote de banco para ambiente sem o HUB
   05 - Service Lines L3, L4 e L5 (cascata da sub-aba Dados Gerais). Idempotente (MERGE pelo texto;
        só altera o que mudou; não apaga nada). As opções vêm do DEV: bloco marcado abaixo.
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF OBJECT_ID('HUB.ServiceLineL3', 'U') IS NULL OR OBJECT_ID('HUB.ServiceLineL4', 'U') IS NULL OR OBJECT_ID('HUB.ServiceLineL5', 'U') IS NULL
BEGIN
    RAISERROR('Tabelas de Service Line não existem. Rode o 01 primeiro.', 16, 1);
    SET NOEXEC ON;
END
GO

IF OBJECT_ID('tempdb..#SL3') IS NOT NULL DROP TABLE #SL3;
IF OBJECT_ID('tempdb..#SL4') IS NOT NULL DROP TABLE #SL4;
IF OBJECT_ID('tempdb..#SL5') IS NOT NULL DROP TABLE #SL5;
CREATE TABLE #SL3 (SharePointId INT NOT NULL, ServiceLineL3 NVARCHAR(255) NOT NULL);
CREATE TABLE #SL4 (SharePointId INT NOT NULL, ServiceLineL3 NVARCHAR(255) NOT NULL, ServiceLineL4 NVARCHAR(255) NOT NULL);
CREATE TABLE #SL5 (SharePointId INT NOT NULL, ServiceLineL4 NVARCHAR(255) NOT NULL, ServiceLineL5 NVARCHAR(255) NOT NULL);

/* >>> INICIO SERVICE LINES: exportação da MUD-01 no DEV (inventário de 07/11), 276 linhas, sem repetidas e sem opções de teste */
INSERT INTO #SL3 VALUES (2, N'Business Tax (DT)');
INSERT INTO #SL3 VALUES (4, N'Finance & Tax Operate (BPS)');
INSERT INTO #SL3 VALUES (8, N'GES - Mobility');
INSERT INTO #SL3 VALUES (7, N'GES - Reward');
INSERT INTO #SL3 VALUES (6, N'HR & Payroll Operate (BPS)');
INSERT INTO #SL3 VALUES (3, N'Indirect Tax');
INSERT INTO #SL3 VALUES (5, N'Legal');
INSERT INTO #SL3 VALUES (1, N'Tax Transformation Consulting');
INSERT INTO #SL4 VALUES (11, N'Business Tax (DT)', N'Business Tax Advisory');
INSERT INTO #SL4 VALUES (14, N'Business Tax (DT)', N'Domestic Tax Compliance (BT)');
INSERT INTO #SL4 VALUES (13, N'Business Tax (DT)', N'Government Grants, Credits & Incentives');
INSERT INTO #SL4 VALUES (5, N'Business Tax (DT)', N'International Tax');
INSERT INTO #SL4 VALUES (9, N'Business Tax (DT)', N'M&A Tax');
INSERT INTO #SL4 VALUES (8, N'Business Tax (DT)', N'Tax Accounting Services');
INSERT INTO #SL4 VALUES (2, N'Business Tax (DT)', N'Transfer Pricing');
INSERT INTO #SL4 VALUES (7, N'Finance & Tax Operate (BPS)', N'Finance Operate (BPS)');
INSERT INTO #SL4 VALUES (15, N'Finance & Tax Operate (BPS)', N'Tax & Statutory Compliance');
INSERT INTO #SL4 VALUES (23, N'GES - Mobility', N'Immigration');
INSERT INTO #SL4 VALUES (24, N'GES - Mobility', N'Mobility Tax');
INSERT INTO #SL4 VALUES (22, N'GES - Reward', N'Executive Compensation');
INSERT INTO #SL4 VALUES (19, N'HR & Payroll Operate (BPS)', N'HR & Payroll Process Solutions (BPS)');
INSERT INTO #SL4 VALUES (18, N'Indirect Tax', N'Domestic Tax Compliance (Indirect)');
INSERT INTO #SL4 VALUES (6, N'Indirect Tax', N'Global Trade');
INSERT INTO #SL4 VALUES (10, N'Indirect Tax', N'VAT / GST / Sales & Use Tax Advisory');
INSERT INTO #SL4 VALUES (20, N'Legal', N'Contracts');
INSERT INTO #SL4 VALUES (21, N'Legal', N'Intangibles, Data & Technology');
INSERT INTO #SL4 VALUES (16, N'Legal', N'Legal Advisory');
INSERT INTO #SL4 VALUES (17, N'Legal', N'Legal Function Transformation');
INSERT INTO #SL4 VALUES (25, N'Legal', N'M&A & Corporate Law');
INSERT INTO #SL4 VALUES (12, N'Legal', N'People Law');
INSERT INTO #SL4 VALUES (3, N'Tax Transformation Consulting', N'Direct Tax Technology');
INSERT INTO #SL4 VALUES (1, N'Tax Transformation Consulting', N'Enterprise Tax Technology');
INSERT INTO #SL4 VALUES (4, N'Tax Transformation Consulting', N'Tax Operating Model Transformation, Tax Data Management & AI');
INSERT INTO #SL5 VALUES (69, N'Business Tax Advisory', N'Assessoria');
INSERT INTO #SL5 VALUES (75, N'Business Tax Advisory', N'BT - Preparação de laudo/estudo');
INSERT INTO #SL5 VALUES (111, N'Contracts', N'Direito Comercial');
INSERT INTO #SL5 VALUES (5, N'Direct Tax Technology', N'BPA/TPS - Implementação/Customização');
INSERT INTO #SL5 VALUES (10, N'Direct Tax Technology', N'Conector - Implem/Custom');
INSERT INTO #SL5 VALUES (25, N'Direct Tax Technology', N'FCi - Implem/Custom');
INSERT INTO #SL5 VALUES (29, N'Direct Tax Technology', N'Implem - 3rd party Tax Sol.');
INSERT INTO #SL5 VALUES (30, N'Direct Tax Technology', N'Implem - Deloitte Tax Sol.');
INSERT INTO #SL5 VALUES (33, N'Direct Tax Technology', N'Implementation - Global Trade');
INSERT INTO #SL5 VALUES (34, N'Direct Tax Technology', N'Implementation - RPA');
INSERT INTO #SL5 VALUES (43, N'Direct Tax Technology', N'Licenciamento soluções locais');
INSERT INTO #SL5 VALUES (44, N'Direct Tax Technology', N'Loan Staff Tax Technology');
INSERT INTO #SL5 VALUES (46, N'Direct Tax Technology', N'Reintegra - Implem/Custom');
INSERT INTO #SL5 VALUES (61, N'Direct Tax Technology', N'TTC - Loan Staff');
INSERT INTO #SL5 VALUES (62, N'Direct Tax Technology', N'TTC Implem de sol. Fisc. Deloitte');
INSERT INTO #SL5 VALUES (63, N'Direct Tax Technology', N'TTC Implem de sol. Fisc. Terceiros');
INSERT INTO #SL5 VALUES (74, N'Domestic Tax Compliance (BT)', N'BT - Loan Staff');
INSERT INTO #SL5 VALUES (82, N'Domestic Tax Compliance (BT)', N'BT Preparação');
INSERT INTO #SL5 VALUES (84, N'Domestic Tax Compliance (BT)', N'BT Revisão');
INSERT INTO #SL5 VALUES (99, N'Domestic Tax Compliance (BT)', N'Diagn ECD');
INSERT INTO #SL5 VALUES (100, N'Domestic Tax Compliance (BT)', N'Diagn ECD/Rev Fiscal IRPJ/CSLL');
INSERT INTO #SL5 VALUES (101, N'Domestic Tax Compliance (BT)', N'Diagn ECF');
INSERT INTO #SL5 VALUES (102, N'Domestic Tax Compliance (BT)', N'Diagn ECF/Rev Fiscal IRPJ/CSLL');
INSERT INTO #SL5 VALUES (166, N'Domestic Tax Compliance (BT)', N'Outros');
INSERT INTO #SL5 VALUES (167, N'Domestic Tax Compliance (BT)', N'Outros Impostos');
INSERT INTO #SL5 VALUES (182, N'Domestic Tax Compliance (BT)', N'Prep ECD');
INSERT INTO #SL5 VALUES (183, N'Domestic Tax Compliance (BT)', N'Prep ECD/ Rev ECF');
INSERT INTO #SL5 VALUES (184, N'Domestic Tax Compliance (BT)', N'Prep ECD/Diagn ECF');
INSERT INTO #SL5 VALUES (185, N'Domestic Tax Compliance (BT)', N'Prep ECD/Rev IRPJ/CSLL');
INSERT INTO #SL5 VALUES (186, N'Domestic Tax Compliance (BT)', N'Prep ECF');
INSERT INTO #SL5 VALUES (187, N'Domestic Tax Compliance (BT)', N'Prep ECF/ Diagn ECD');
INSERT INTO #SL5 VALUES (188, N'Domestic Tax Compliance (BT)', N'Prep ECF/ Prep ECD');
INSERT INTO #SL5 VALUES (189, N'Domestic Tax Compliance (BT)', N'Prep ECF/ Rev ECD');
INSERT INTO #SL5 VALUES (190, N'Domestic Tax Compliance (BT)', N'Prep ECF/Rev IRPJ/CSLL');
INSERT INTO #SL5 VALUES (194, N'Domestic Tax Compliance (BT)', N'PrepECD/DiagnECF/RevFiscal');
INSERT INTO #SL5 VALUES (195, N'Domestic Tax Compliance (BT)', N'PrepECD/RevECF/RevFiscal');
INSERT INTO #SL5 VALUES (196, N'Domestic Tax Compliance (BT)', N'PrepECF/DiagnECD/RevFiscal');
INSERT INTO #SL5 VALUES (197, N'Domestic Tax Compliance (BT)', N'PrepECF/PrepECD/RevFiscal');
INSERT INTO #SL5 VALUES (198, N'Domestic Tax Compliance (BT)', N'PrepECF/RevECD/RevFiscal');
INSERT INTO #SL5 VALUES (209, N'Domestic Tax Compliance (BT)', N'Rev ECD');
INSERT INTO #SL5 VALUES (210, N'Domestic Tax Compliance (BT)', N'Rev ECD/ Diagn ECF');
INSERT INTO #SL5 VALUES (211, N'Domestic Tax Compliance (BT)', N'Rev ECD/ Rev Fiscal IRPJ/ CSLL');
INSERT INTO #SL5 VALUES (212, N'Domestic Tax Compliance (BT)', N'Rev ECF');
INSERT INTO #SL5 VALUES (213, N'Domestic Tax Compliance (BT)', N'Rev ECF/ Rev Fiscal IRPJ/ CSLL');
INSERT INTO #SL5 VALUES (214, N'Domestic Tax Compliance (BT)', N'Rev ECF/Diagn ECD');
INSERT INTO #SL5 VALUES (215, N'Domestic Tax Compliance (BT)', N'Rev ECF/Rev ECD');
INSERT INTO #SL5 VALUES (216, N'Domestic Tax Compliance (BT)', N'Rev IRPJ/CSLL');
INSERT INTO #SL5 VALUES (217, N'Domestic Tax Compliance (BT)', N'RevECD/DiagnECF/RevFiscal');
INSERT INTO #SL5 VALUES (218, N'Domestic Tax Compliance (BT)', N'RevECF/DiagnECD/RevFiscal');
INSERT INTO #SL5 VALUES (219, N'Domestic Tax Compliance (BT)', N'RevECF/RevECD/RevFiscal');
INSERT INTO #SL5 VALUES (96, N'Domestic Tax Compliance (Indirect)', N'Diag de Obrigações Acessórias');
INSERT INTO #SL5 VALUES (97, N'Domestic Tax Compliance (Indirect)', N'Diag Fisc & Obrig & Retif');
INSERT INTO #SL5 VALUES (98, N'Domestic Tax Compliance (Indirect)', N'Diagn e Retificação');
INSERT INTO #SL5 VALUES (103, N'Domestic Tax Compliance (Indirect)', N'Diagn Fiscal e Diag de Obrig');
INSERT INTO #SL5 VALUES (121, N'Domestic Tax Compliance (Indirect)', N'Elab/Ret de Obrigações');
INSERT INTO #SL5 VALUES (142, N'Domestic Tax Compliance (Indirect)', N'IT - Loan Staff');
INSERT INTO #SL5 VALUES (1, N'Enterprise Tax Technology', N'A.M.S RPA/Automation');
INSERT INTO #SL5 VALUES (2, N'Enterprise Tax Technology', N'A.M.S. - 3rd party  Global Trade');
INSERT INTO #SL5 VALUES (3, N'Enterprise Tax Technology', N'A.M.S. - Tax Solutions');
INSERT INTO #SL5 VALUES (6, N'Enterprise Tax Technology', N'BPA/TPS - Licenciamento');
INSERT INTO #SL5 VALUES (11, N'Enterprise Tax Technology', N'Conector - Licenciamento');
INSERT INTO #SL5 VALUES (26, N'Enterprise Tax Technology', N'Fci - Licenciamento');
INSERT INTO #SL5 VALUES (28, N'Enterprise Tax Technology', N'IaaS offering');
INSERT INTO #SL5 VALUES (31, N'Enterprise Tax Technology', N'Implementação ERP');
INSERT INTO #SL5 VALUES (32, N'Enterprise Tax Technology', N'Implementation - ERPs');
INSERT INTO #SL5 VALUES (47, N'Enterprise Tax Technology', N'Reintegra - Licenciamento');
INSERT INTO #SL5 VALUES (48, N'Enterprise Tax Technology', N'SaaS off. - Deloitte Sol.');
INSERT INTO #SL5 VALUES (49, N'Enterprise Tax Technology', N'SaaS off.- 3rd Party Glob Sol.');
INSERT INTO #SL5 VALUES (50, N'Enterprise Tax Technology', N'SaaS off.- 3rd Party Sol.');
INSERT INTO #SL5 VALUES (51, N'Enterprise Tax Technology', N'SaaS off.- Deloitte Glob Sol.');
INSERT INTO #SL5 VALUES (52, N'Enterprise Tax Technology', N'SaaS offering - RPAs');
INSERT INTO #SL5 VALUES (64, N'Enterprise Tax Technology', N'TTC Licenciamento Soluções Globais');
INSERT INTO #SL5 VALUES (65, N'Enterprise Tax Technology', N'TTC Licenciamento Soluções Locais');
INSERT INTO #SL5 VALUES (123, N'Executive Compensation', N'Executive Compensation Advisory');
INSERT INTO #SL5 VALUES (72, N'Finance Operate (BPS)', N'BPS - Loan Staff');
INSERT INTO #SL5 VALUES (21, N'Finance Operate (BPS)', N'Deloitte Technology Management Service Informática');
INSERT INTO #SL5 VALUES (22, N'Finance Operate (BPS)', N'Deloitte Technology Management Service Suporte Téc');
INSERT INTO #SL5 VALUES (130, N'Finance Operate (BPS)', N'Full Operate');
INSERT INTO #SL5 VALUES (156, N'Finance Operate (BPS)', N'Loan Staff - Financeiro');
INSERT INTO #SL5 VALUES (157, N'Finance Operate (BPS)', N'Loan Staff de posições chave');
INSERT INTO #SL5 VALUES (165, N'Finance Operate (BPS)', N'Operate Contábil');
INSERT INTO #SL5 VALUES (168, N'Finance Operate (BPS)', N'Outsourcing - contas a pagar');
INSERT INTO #SL5 VALUES (169, N'Finance Operate (BPS)', N'Outsourcing - contas a receber');
INSERT INTO #SL5 VALUES (170, N'Finance Operate (BPS)', N'Outsourcing contábil e Fiscal');
INSERT INTO #SL5 VALUES (171, N'Finance Operate (BPS)', N'Outsourcing de Faturamento');
INSERT INTO #SL5 VALUES (191, N'Finance Operate (BPS)', N'Prep.demonst. Financ. e relat.');
INSERT INTO #SL5 VALUES (199, N'Finance Operate (BPS)', N'Provisões de impostos');
INSERT INTO #SL5 VALUES (206, N'Finance Operate (BPS)', N'Relatórios estatutários');
INSERT INTO #SL5 VALUES (207, N'Finance Operate (BPS)', N'Relatórios gerenciais');
INSERT INTO #SL5 VALUES (224, N'Finance Operate (BPS)', N'Serv. de controladoria');
INSERT INTO #SL5 VALUES (225, N'Finance Operate (BPS)', N'Serv. de orçamento');
INSERT INTO #SL5 VALUES (226, N'Finance Operate (BPS)', N'Serv. de Tesouraria');
INSERT INTO #SL5 VALUES (227, N'Finance Operate (BPS)', N'Serv. de transição de ativid.');
INSERT INTO #SL5 VALUES (228, N'Finance Operate (BPS)', N'Serv. Especiais-Contabilidade');
INSERT INTO #SL5 VALUES (230, N'Finance Operate (BPS)', N'Serv.entrega de obrig. fiscais');
INSERT INTO #SL5 VALUES (231, N'Finance Operate (BPS)', N'Serv.fechamento e obrig.anuais');
INSERT INTO #SL5 VALUES (13, N'Global Trade', N'Customs Classification');
INSERT INTO #SL5 VALUES (14, N'Global Trade', N'Customs Compliance');
INSERT INTO #SL5 VALUES (15, N'Global Trade', N'Customs FTA');
INSERT INTO #SL5 VALUES (16, N'Global Trade', N'Customs Licenses&Registrations');
INSERT INTO #SL5 VALUES (17, N'Global Trade', N'Customs Loan Staff');
INSERT INTO #SL5 VALUES (18, N'Global Trade', N'Customs Process Mapping');
INSERT INTO #SL5 VALUES (27, N'Global Trade', N'Global Trade 360');
INSERT INTO #SL5 VALUES (55, N'Global Trade', N'Special Regimes Projects');
INSERT INTO #SL5 VALUES (73, N'Government Grants, Credits & Incentives', N'BT - Incentivos Fiscais Sudam/Sudene');
INSERT INTO #SL5 VALUES (173, N'Government Grants, Credits & Incentives', N'P&D + Mover');
INSERT INTO #SL5 VALUES (105, N'HR & Payroll Process Solutions (BPS)', N'Diagn. de obrig (e-Social/out)');
INSERT INTO #SL5 VALUES (119, N'HR & Payroll Process Solutions (BPS)', N'D-Tracker Labor');
INSERT INTO #SL5 VALUES (131, N'HR & Payroll Process Solutions (BPS)', N'Gestão de FAP');
INSERT INTO #SL5 VALUES (133, N'HR & Payroll Process Solutions (BPS)', N'GT Co-sourcing');
INSERT INTO #SL5 VALUES (148, N'HR & Payroll Process Solutions (BPS)', N'Labor & Social Security Advisory – (Consultas, Oportunidades e Riscos)');
INSERT INTO #SL5 VALUES (152, N'HR & Payroll Process Solutions (BPS)', N'Lev. de créditos prev.');
INSERT INTO #SL5 VALUES (162, N'HR & Payroll Process Solutions (BPS)', N'Mobilização de efetivos');
INSERT INTO #SL5 VALUES (163, N'HR & Payroll Process Solutions (BPS)', N'Oper.de proc-shadow pay, etc');
INSERT INTO #SL5 VALUES (174, N'HR & Payroll Process Solutions (BPS)', N'Payroll - Loan Staff');
INSERT INTO #SL5 VALUES (175, N'HR & Payroll Process Solutions (BPS)', N'Payroll BPO');
INSERT INTO #SL5 VALUES (176, N'HR & Payroll Process Solutions (BPS)', N'Payroll Co-sourcing');
INSERT INTO #SL5 VALUES (208, N'HR & Payroll Process Solutions (BPS)', N'Ret. de obrig. (GFIP e outras)');
INSERT INTO #SL5 VALUES (222, N'HR & Payroll Process Solutions (BPS)', N'Semin., treinam. eventos');
INSERT INTO #SL5 VALUES (134, N'Immigration', N'Imigração');
INSERT INTO #SL5 VALUES (112, N'Intangibles, Data & Technology', N'Direito Digital');
INSERT INTO #SL5 VALUES (118, N'Intangibles, Data & Technology', N'DPO as a Service');
INSERT INTO #SL5 VALUES (67, N'International Tax', N'APA / MAP');
INSERT INTO #SL5 VALUES (12, N'International Tax', N'Customs Advisory');
INSERT INTO #SL5 VALUES (19, N'International Tax', N'Customs Special Regimes');
INSERT INTO #SL5 VALUES (20, N'International Tax', N'Customs Strategy');
INSERT INTO #SL5 VALUES (139, N'International Tax', N'International Tax Compliance');
INSERT INTO #SL5 VALUES (140, N'International Tax', N'International Tax Controversy');
INSERT INTO #SL5 VALUES (45, N'International Tax', N'Planejamento Tributário');
INSERT INTO #SL5 VALUES (54, N'International Tax', N'Site Location');
INSERT INTO #SL5 VALUES (56, N'International Tax', N'Sup no Pleito de Reg. Esp.');
INSERT INTO #SL5 VALUES (88, N'Legal Advisory', N'Compliance e Regulatório');
INSERT INTO #SL5 VALUES (113, N'Legal Advisory', N'Direito Societário');
INSERT INTO #SL5 VALUES (155, N'Legal Advisory', N'Litígios');
INSERT INTO #SL5 VALUES (158, N'Legal Advisory', N'Mapeamento Jurídico');
INSERT INTO #SL5 VALUES (92, N'Legal Function Transformation', N'Consultoria Jurídica Perm.');
INSERT INTO #SL5 VALUES (95, N'Legal Function Transformation', N'Depto Jur Cons. Estrat e Oper');
INSERT INTO #SL5 VALUES (150, N'Legal Function Transformation', N'Legal - Loan Staff');
INSERT INTO #SL5 VALUES (151, N'Legal Function Transformation', N'Legal Operate Hub LOH');
INSERT INTO #SL5 VALUES (172, N'Legal Function Transformation', N'Outsourcing do dept. jur');
INSERT INTO #SL5 VALUES (223, N'Legal Function Transformation', N'Seminários e Palestras');
INSERT INTO #SL5 VALUES (237, N'Legal Function Transformation', N'Tech For Legal');
INSERT INTO #SL5 VALUES (164, N'M&A & Corporate Law', N'Operações de M&A');
INSERT INTO #SL5 VALUES (77, N'M&A Tax', N'BT Due Diligence');
INSERT INTO #SL5 VALUES (78, N'M&A Tax', N'BT Indirect tax Vendor Assist');
INSERT INTO #SL5 VALUES (79, N'M&A Tax', N'BT Labor Vendor Assist');
INSERT INTO #SL5 VALUES (80, N'M&A Tax', N'BT Labor Vendor Due Diligence');
INSERT INTO #SL5 VALUES (81, N'M&A Tax', N'BT PMI');
INSERT INTO #SL5 VALUES (83, N'M&A Tax', N'BT Reestruturação Societária');
INSERT INTO #SL5 VALUES (108, N'M&A Tax', N'Direct tax Vendor As');
INSERT INTO #SL5 VALUES (109, N'M&A Tax', N'Direct taxes acqu. Due Dilig.');
INSERT INTO #SL5 VALUES (110, N'M&A Tax', N'Direct taxes Vendor Due Dilig.');
INSERT INTO #SL5 VALUES (120, N'M&A Tax', N'Due Diligence');
INSERT INTO #SL5 VALUES (124, N'M&A Tax', N'Fact book Estrat. Int.');
INSERT INTO #SL5 VALUES (125, N'M&A Tax', N'Fact book Estrat. Local');
INSERT INTO #SL5 VALUES (126, N'M&A Tax', N'Fact book IFRW estrat.');
INSERT INTO #SL5 VALUES (127, N'M&A Tax', N'Fact book IFRW PV');
INSERT INTO #SL5 VALUES (128, N'M&A Tax', N'Fact book PV Int.');
INSERT INTO #SL5 VALUES (129, N'M&A Tax', N'Fact book PV local');
INSERT INTO #SL5 VALUES (135, N'M&A Tax', N'Indirect taxes acqu Due Dilig.');
INSERT INTO #SL5 VALUES (136, N'M&A Tax', N'Indirect taxes Vendor Due Dili');
INSERT INTO #SL5 VALUES (37, N'M&A Tax', N'IT - Transaction Tax Structuring');
INSERT INTO #SL5 VALUES (39, N'M&A Tax', N'IT Due Diligence');
INSERT INTO #SL5 VALUES (40, N'M&A Tax', N'IT PMI');
INSERT INTO #SL5 VALUES (41, N'M&A Tax', N'IT Reestruturação Societária');
INSERT INTO #SL5 VALUES (149, N'M&A Tax', N'Labor acquisition Due Diligenc');
INSERT INTO #SL5 VALUES (234, N'M&A Tax', N'Sup. em reest societária');
INSERT INTO #SL5 VALUES (60, N'M&A Tax', N'Transaction Tax Structuring');
INSERT INTO #SL5 VALUES (159, N'Mobility Tax', N'Mobility - Tax Advisory');
INSERT INTO #SL5 VALUES (160, N'Mobility Tax', N'Mobility - Tax Compliance');
INSERT INTO #SL5 VALUES (161, N'Mobility Tax', N'Mobility Tax Technology');
INSERT INTO #SL5 VALUES (233, N'Mobility Tax', N'Strategic Glob Mob Advisory');
INSERT INTO #SL5 VALUES (70, N'People Law', N'Aval e planej. estratégico');
INSERT INTO #SL5 VALUES (91, N'People Law', N'Consult técni|Demanda espec.');
INSERT INTO #SL5 VALUES (114, N'People Law', N'Direito Trab. e Prev.');
INSERT INTO #SL5 VALUES (122, N'People Law', N'Estrat. e gestão de conting.');
INSERT INTO #SL5 VALUES (87, N'Tax & Statutory Compliance', N'Compl. Imp. Diretos e Ind.');
INSERT INTO #SL5 VALUES (89, N'Tax & Statutory Compliance', N'Compliance Imp. Indiretos');
INSERT INTO #SL5 VALUES (90, N'Tax & Statutory Compliance', N'Compliance Impostos Direto');
INSERT INTO #SL5 VALUES (229, N'Tax & Statutory Compliance', N'Serv. para start-ups');
INSERT INTO #SL5 VALUES (232, N'Tax & Statutory Compliance', N'Serviços especiais - fiscal');
INSERT INTO #SL5 VALUES (235, N'Tax & Statutory Compliance', N'Suporte a Auditorias');
INSERT INTO #SL5 VALUES (76, N'Tax Accounting Services', N'BT - Suporte a auditoria');
INSERT INTO #SL5 VALUES (35, N'Tax Accounting Services', N'IT - Suporte a auditoria');
INSERT INTO #SL5 VALUES (57, N'Tax Accounting Services', N'Suporte a auditoria');
INSERT INTO #SL5 VALUES (240, N'Tax Accounting Services', N'TP - Suporte a auditoria');
INSERT INTO #SL5 VALUES (9, N'Tax Operating Model Transformation, Tax Data Management & AI', N'Client''s Operation support');
INSERT INTO #SL5 VALUES (53, N'Tax Operating Model Transformation, Tax Data Management & AI', N'Serv. de TI para impostos');
INSERT INTO #SL5 VALUES (4, N'Transfer Pricing', N'advisory / Cons. Perm.');
INSERT INTO #SL5 VALUES (66, N'Transfer Pricing', N'Análise Econômica');
INSERT INTO #SL5 VALUES (68, N'Transfer Pricing', N'Apuração de TP');
INSERT INTO #SL5 VALUES (71, N'Transfer Pricing', N'Benchmarking (TP)');
INSERT INTO #SL5 VALUES (7, N'Transfer Pricing', N'BT - Tax Advisory');
INSERT INTO #SL5 VALUES (8, N'Transfer Pricing', N'BT - Treinamento a cliente');
INSERT INTO #SL5 VALUES (85, N'Transfer Pricing', N'BT Trabalhos de consulta');
INSERT INTO #SL5 VALUES (94, N'Transfer Pricing', N'Debt Pricing');
INSERT INTO #SL5 VALUES (23, N'Transfer Pricing', N'Diag de Proced Tribut');
INSERT INTO #SL5 VALUES (107, N'Transfer Pricing', N'Diagnóstico de TP para OCDE');
INSERT INTO #SL5 VALUES (24, N'Transfer Pricing', N'Diagnóstico fiscal');
INSERT INTO #SL5 VALUES (115, N'Transfer Pricing', N'Diverted Profit Tax (DPT)');
INSERT INTO #SL5 VALUES (116, N'Transfer Pricing', N'Docum. (CPL, PIC, PVA, PVV)');
INSERT INTO #SL5 VALUES (117, N'Transfer Pricing', N'Documentação para OCDE');
INSERT INTO #SL5 VALUES (132, N'Transfer Pricing', N'Gestão de TP');
INSERT INTO #SL5 VALUES (137, N'Transfer Pricing', N'Intelectual Property');
INSERT INTO #SL5 VALUES (138, N'Transfer Pricing', N'International Tax Advisory');
INSERT INTO #SL5 VALUES (36, N'Transfer Pricing', N'IT - Tax Advisory');
INSERT INTO #SL5 VALUES (38, N'Transfer Pricing', N'IT - Treinamento a cliente');
INSERT INTO #SL5 VALUES (42, N'Transfer Pricing', N'IT Trabalhos de consulta');
INSERT INTO #SL5 VALUES (154, N'Transfer Pricing', N'Levantamento de Crédito');
INSERT INTO #SL5 VALUES (192, N'Transfer Pricing', N'Preparação (CBCR)');
INSERT INTO #SL5 VALUES (204, N'Transfer Pricing', N'Reintegra - Apuração');
INSERT INTO #SL5 VALUES (205, N'Transfer Pricing', N'Reintegra - Revisão');
INSERT INTO #SL5 VALUES (220, N'Transfer Pricing', N'Revisão - (CBCR)');
INSERT INTO #SL5 VALUES (221, N'Transfer Pricing', N'Revisão de TP');
INSERT INTO #SL5 VALUES (238, N'Transfer Pricing', N'TP - Loan Staff');
INSERT INTO #SL5 VALUES (239, N'Transfer Pricing', N'TP - Preparação de laudo/estudo');
INSERT INTO #SL5 VALUES (59, N'Transfer Pricing', N'TP - Suporte a Fiscalização');
INSERT INTO #SL5 VALUES (241, N'Transfer Pricing', N'TP - Tax Advisory');
INSERT INTO #SL5 VALUES (242, N'Transfer Pricing', N'TP Preparação');
INSERT INTO #SL5 VALUES (243, N'Transfer Pricing', N'TP Revisão');
INSERT INTO #SL5 VALUES (86, N'VAT / GST / Sales & Use Tax Advisory', N'Cálc dec. med. Jud.');
INSERT INTO #SL5 VALUES (93, N'VAT / GST / Sales & Use Tax Advisory', N'Customs RPA');
INSERT INTO #SL5 VALUES (104, N'VAT / GST / Sales & Use Tax Advisory', N'Diagn saldos fiscais credores');
INSERT INTO #SL5 VALUES (106, N'VAT / GST / Sales & Use Tax Advisory', N'Diagnóstico de oportunidades');
INSERT INTO #SL5 VALUES (141, N'VAT / GST / Sales & Use Tax Advisory', N'IT - Licenciamento de Soluções Deloitte');
INSERT INTO #SL5 VALUES (143, N'VAT / GST / Sales & Use Tax Advisory', N'IT - Preparação de estudo técnico');
INSERT INTO #SL5 VALUES (144, N'VAT / GST / Sales & Use Tax Advisory', N'IT - Suporte a fiscalizações');
INSERT INTO #SL5 VALUES (145, N'VAT / GST / Sales & Use Tax Advisory', N'IT Implem de sol. Fisc. Deloitte');
INSERT INTO #SL5 VALUES (146, N'VAT / GST / Sales & Use Tax Advisory', N'IT Implem de sol. Fisc. Terceiros');
INSERT INTO #SL5 VALUES (147, N'VAT / GST / Sales & Use Tax Advisory', N'IT Licenciamento Soluções Globais');
INSERT INTO #SL5 VALUES (153, N'VAT / GST / Sales & Use Tax Advisory', N'Lev. de opor.');
INSERT INTO #SL5 VALUES (177, N'VAT / GST / Sales & Use Tax Advisory', N'PCAT 207 (apenas SP)');
INSERT INTO #SL5 VALUES (178, N'VAT / GST / Sales & Use Tax Advisory', N'PCAT 207 e diagn');
INSERT INTO #SL5 VALUES (179, N'VAT / GST / Sales & Use Tax Advisory', N'PCAT 83 (apenas SP)');
INSERT INTO #SL5 VALUES (180, N'VAT / GST / Sales & Use Tax Advisory', N'PCAT 83 (apenas SP) e Diagn');
INSERT INTO #SL5 VALUES (181, N'VAT / GST / Sales & Use Tax Advisory', N'PCAT 83, PCAT 207 e diagn.');
INSERT INTO #SL5 VALUES (193, N'VAT / GST / Sales & Use Tax Advisory', N'Preparação de laudo');
INSERT INTO #SL5 VALUES (200, N'VAT / GST / Sales & Use Tax Advisory', N'Recup de outros tributos');
INSERT INTO #SL5 VALUES (201, N'VAT / GST / Sales & Use Tax Advisory', N'Recuperação de ICMS-ST');
INSERT INTO #SL5 VALUES (202, N'VAT / GST / Sales & Use Tax Advisory', N'Recuperação ICMS & Diagn');
INSERT INTO #SL5 VALUES (203, N'VAT / GST / Sales & Use Tax Advisory', N'Recuperação ICMS (outras Ufs)');
INSERT INTO #SL5 VALUES (58, N'VAT / GST / Sales & Use Tax Advisory', N'Suporte a fiscalizações');
INSERT INTO #SL5 VALUES (236, N'VAT / GST / Sales & Use Tax Advisory', N'Suporte na Implementação de soluções de terceiros');
/* <<< FIM SERVICE LINES */

IF NOT EXISTS (SELECT 1 FROM #SL3) PRINT 'Bloco de Service Lines vazio: nada a carregar.';

-- Os três níveis numa transação só: erro em um nível não deixa os outros pela metade
BEGIN TRANSACTION;

MERGE [HUB].[ServiceLineL3] AS t
USING (SELECT ServiceLineL3, MIN(SharePointId) AS SharePointId FROM #SL3 GROUP BY ServiceLineL3) AS s ON t.ServiceLineL3 = s.ServiceLineL3
WHEN MATCHED AND t.SharePointId <> s.SharePointId THEN UPDATE SET SharePointId = s.SharePointId
WHEN NOT MATCHED BY TARGET THEN INSERT (SharePointId, ServiceLineL3) VALUES (s.SharePointId, s.ServiceLineL3);

MERGE [HUB].[ServiceLineL4] AS t
USING (SELECT ServiceLineL3, ServiceLineL4, MIN(SharePointId) AS SharePointId FROM #SL4 GROUP BY ServiceLineL3, ServiceLineL4) AS s
   ON t.ServiceLineL3 = s.ServiceLineL3 AND t.ServiceLineL4 = s.ServiceLineL4
WHEN MATCHED AND t.SharePointId <> s.SharePointId THEN UPDATE SET SharePointId = s.SharePointId
WHEN NOT MATCHED BY TARGET THEN INSERT (SharePointId, ServiceLineL3, ServiceLineL4) VALUES (s.SharePointId, s.ServiceLineL3, s.ServiceLineL4);

MERGE [HUB].[ServiceLineL5] AS t
USING (SELECT ServiceLineL4, ServiceLineL5, MIN(SharePointId) AS SharePointId FROM #SL5 GROUP BY ServiceLineL4, ServiceLineL5) AS s
   ON t.ServiceLineL4 = s.ServiceLineL4 AND t.ServiceLineL5 = s.ServiceLineL5
WHEN MATCHED AND t.SharePointId <> s.SharePointId THEN UPDATE SET SharePointId = s.SharePointId
WHEN NOT MATCHED BY TARGET THEN INSERT (SharePointId, ServiceLineL4, ServiceLineL5) VALUES (s.SharePointId, s.ServiceLineL4, s.ServiceLineL5);

COMMIT TRANSACTION;

DROP TABLE #SL3; DROP TABLE #SL4; DROP TABLE #SL5;
GO

/* Conferência: quantidade por nível (L4 e L5 sem pai no nível de cima indicam carga incompleta) */
SELECT N'ServiceLineL3' AS Tabela, (SELECT COUNT(*) FROM [HUB].[ServiceLineL3]) AS Linhas, 0 AS SemPai
UNION ALL SELECT N'ServiceLineL4', (SELECT COUNT(*) FROM [HUB].[ServiceLineL4]),
       (SELECT COUNT(*) FROM [HUB].[ServiceLineL4] c WHERE NOT EXISTS (SELECT 1 FROM [HUB].[ServiceLineL3] p WHERE p.ServiceLineL3 = c.ServiceLineL3))
UNION ALL SELECT N'ServiceLineL5', (SELECT COUNT(*) FROM [HUB].[ServiceLineL5]),
       (SELECT COUNT(*) FROM [HUB].[ServiceLineL5] c WHERE NOT EXISTS (SELECT 1 FROM [HUB].[ServiceLineL4] p WHERE p.ServiceLineL4 = c.ServiceLineL4));
GO
SET NOEXEC OFF;
GO
