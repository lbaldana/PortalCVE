SET NOEXEC OFF;
GO
/* =====================================================================================
   HUB CVE - Pacote de banco para ambiente sem o HUB
   01 - Schema HUB e tabelas da tela de solicitações. Idempotente: só cria o que não existe.
   - HUB.HUBOpportunities: solicitação. Colunas de negócio aceitam NULL (o rascunho pode ser salvo incompleto);
     a obrigatoriedade é validada na submissão. StatusSolicitacao: 1=Rascunho, 2=Submetida.
   - HUB.HUBOpportunitySplit: splits da solicitação (1..N), apagadas junto com ela.
   - HUB.ERSOpcoesEscolha: opções das listas da tela (OpcaoPai = opção do campo pai nas listas em cascata).
   - HUB.ServiceLineL3 / L4 / L5: Service Lines em cascata.
   ===================================================================================== */
SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF SCHEMA_ID('HUB') IS NULL EXEC('CREATE SCHEMA [HUB]');
GO

IF OBJECT_ID('HUB.HUBOpportunities', 'U') IS NULL
BEGIN
    CREATE TABLE [HUB].[HUBOpportunities]
    (
        [Id] BIGINT IDENTITY(1,1) NOT NULL,
        [TipoRequisicao] NVARCHAR(255) NULL,
        [TipoTarget] NVARCHAR(255) NULL,
        [NivelSuporte] NVARCHAR(255) NULL,
        [TipoDocumento] NVARCHAR(255) NULL,
        [Documento] NVARCHAR(50) NULL,
        [Cliente] NVARCHAR(255) NULL,
        [GUP] NVARCHAR(255) NULL,
        [OutrasServiceLines] NVARCHAR(255) NULL,
        [ServiceLinesAdicionais] NVARCHAR(255) NULL,
        [OutrasEmpresasEnvolvidas] NVARCHAR(255) NULL,
        [TituloOportunidade] NVARCHAR(255) NULL,
        [DescricaoOportunidade] NVARCHAR(2000) NULL,
        [DescricaoOportunidadeIngles] NVARCHAR(2000) NULL,
        [TipoEngagement] NVARCHAR(255) NULL,
        [OrigemOportunidade] NVARCHAR(255) NULL,
        [NumeroApjnet] BIGINT NULL,
        [ExpectedHours] INT NULL,
        [ExpectedAmountBRL] DECIMAL(18,2) NULL,
        [OpportunityStatus] NVARCHAR(255) NULL,
        [OpportunityCloseDate] DATETIME2(3) NULL,
        [ExpectedStartDate] DATETIME2(3) NULL,
        [ProjectedCloseDate] DATETIME2(3) NULL,
        [EngagementCriado] BIT NULL,
        [EngagementOrigem] NVARCHAR(255) NULL,
        [OportunidadePredecessora] NVARCHAR(255) NULL,
        [OpportunityType] NVARCHAR(255) NULL,
        [BillingArrangement] NVARCHAR(255) NULL,
        [HaveraInteracaoEntidadeLocal] NVARCHAR(255) NULL,
        [ServiceLineL3] NVARCHAR(255) NULL,
        [ServiceLineL4] NVARCHAR(255) NULL,
        [LocalClientServiceLevel] NVARCHAR(255) NULL,
        [DeloitteparaoFaturamento] NVARCHAR(255) NULL,
        [CidadedeEmissaodoFaturamento] NVARCHAR(255) NULL,
        [ServiceClassifiedAsInnovation] NVARCHAR(255) NULL,
        [OfferClassifiedAsNonTraditionalBM] NVARCHAR(255) NULL,
        [InvestorDevelopInnovationEngagement] NVARCHAR(255) NULL,
        [Oralliance] NVARCHAR(255) NULL,
        [StrategicGrowthOffering] NVARCHAR(255) NULL,
        [Operate] NVARCHAR(255) NULL,
        [PercentualOperate] DECIMAL(5,2) NULL,
        [OperateType] NVARCHAR(255) NULL,
        [HonorariosContingentes] NVARCHAR(255) NULL,
        [PDD] NVARCHAR(255) NULL,
        [UtilizacaoTerceiros] NVARCHAR(255) NULL,
        [RiscoCliente] NVARCHAR(255) NULL,
        [RiscoTrabalho] NVARCHAR(255) NULL,
        [Riscofinal] NVARCHAR(255) NULL,
        [AreaDetalhamentoDespesas] NVARCHAR(2000) NULL,
        [Socio] NVARCHAR(255) NULL,
        [GerenteOwner] NVARCHAR(255) NULL,
        [Diretor] NVARCHAR(255) NULL,
        [GerenteSuplente] NVARCHAR(255) NULL,
        [SalesManager] NVARCHAR(255) NULL,
        [PercentualSalesManager] DECIMAL(5,2) NULL,
        [SalesPartner] NVARCHAR(255) NULL,
        [PercentualSalesPartner] DECIMAL(5,2) NULL,
        [PON] NVARCHAR(255) NULL,
        [ResponsavelCelula] NVARCHAR(255) NULL,
        [ResponsavelCSC] NVARCHAR(255) NULL,
        [PessoaNoCliente] NVARCHAR(255) NULL,
        [EmailContato] NVARCHAR(255) NULL,
        [TelefoneContato] NVARCHAR(255) NULL,
        [PosicaoEmpresa] NVARCHAR(255) NULL,
        [FinalidadedoContato] NVARCHAR(255) NULL,
        [DataEnvioDraft] DATETIME2(3) NULL,
        [DataEnvioFinal] DATETIME2(3) NULL,
        [DataAceite] DATETIME2(3) NULL,
        [LinkdoCLM] NVARCHAR(1000) NULL,
        [NumEnvioPAF] BIGINT NULL,
        [GerenteOptouSolicitar] BIT NULL,
        [DataInicio] DATETIME2(3) NULL,
        [DataFim] DATETIME2(3) NULL,
        [SolicitacaoBCK] NVARCHAR(255) NULL,
        [AnalistaResponsavel] NVARCHAR(255) NULL,
        [ReservadoTextoBCK] NVARCHAR(MAX) NULL,
        [DataPesquisa] DATETIME2(3) NULL,
        [DataEnvioSRM] DATETIME2(3) NULL,
        [ReservadoTextoDESCSRM] NVARCHAR(MAX) NULL,
        [NumeroDCCs] BIGINT NULL,
        [DataInicioDCCs] DATETIME2(3) NULL,
        [DataFimDCCs] DATETIME2(3) NULL,
        [AnalistaDCCs] NVARCHAR(255) NULL,
        [ReservaTextoDCCs] NVARCHAR(MAX) NULL,
        [NumeroDMRs] BIGINT NULL,
        [DataInicioDRMs] DATETIME2(3) NULL,
        [DataFimDRMs] DATETIME2(3) NULL,
        [ReservadoTextoDRMs] NVARCHAR(MAX) NULL,
        [CidadeEmissaoFaturamento] NVARCHAR(255) NULL,
        [Deloitte_Para_Faturamento] NVARCHAR(255) NULL,
        [CriadoPorEmail] NVARCHAR(255) NULL,
        [Business] NVARCHAR(10) NULL,
        [OpportunityLeaderNome] NVARCHAR(255) NULL,
        [OpportunityLeaderEmail] NVARCHAR(255) NULL,
        [DespesasTransferenciaHonorarios] BIT NULL,
        [DespesasFaturamento] BIT NULL,
        [UtilizarDrmsExistente] NVARCHAR(255) NULL,
        [NumeroCaseDrms] NVARCHAR(50) NULL,
        [JupiterOpportunityId] NVARCHAR(50) NULL,
        [Stage] NVARCHAR(50) NULL,
        [Probability] INT NULL,
        [PrimaryGeography] NVARCHAR(100) NULL,
        [EnglishAccountName] NVARCHAR(255) NULL,
        [ContractingCurrency] NVARCHAR(50) NULL,
        [ImoSgo] NVARCHAR(255) NULL,
        [Recurring] NVARCHAR(10) NULL,
        [EligibleForRenewal] NVARCHAR(10) NULL,
        [ExpectedCloseDate] DATE NULL,
        [GrossMargin] DECIMAL(5,2) NULL,
        [AlternativeDeliveryModels] NVARCHAR(500) NULL,
        [IsParentFrameworkAgreement] NVARCHAR(50) NULL,
        [IsChildFrameworkAgreement] NVARCHAR(50) NULL,
        [OfficeLocation] NVARCHAR(255) NULL,
        [OpportunityGroupName] NVARCHAR(255) NULL,
        [DeloitteLegalEntity] NVARCHAR(255) NULL,
        [OralsAnticipated] NVARCHAR(50) NULL,
        [RfpProcess] NVARCHAR(50) NULL,
        [OpportunityStartDate] DATE NULL,
        [EngagementIndustry] NVARCHAR(255) NULL,
        [EngagementSector] NVARCHAR(255) NULL,
        [TagAssignments] NVARCHAR(500) NULL,
        [G2GOverallRating] NVARCHAR(50) NULL,
        [RelationshipsQ1] NVARCHAR(50) NULL,
        [RelationshipsQ2] NVARCHAR(10) NULL,
        [RelationshipsQ3] NVARCHAR(10) NULL,
        [RelationshipsQ4] NVARCHAR(10) NULL,
        [RelationshipsQ5] NVARCHAR(1000) NULL,
        [RelationshipsQ6] NVARCHAR(1000) NULL,
        [BrandQ1] NVARCHAR(50) NULL,
        [BrandQ2] NVARCHAR(10) NULL,
        [BrandQ3] NVARCHAR(10) NULL,
        [BrandQ4] NVARCHAR(10) NULL,
        [BrandQ5] NVARCHAR(100) NULL,
        [BrandQ6] NVARCHAR(1000) NULL,
        [BrandQ7] NVARCHAR(1000) NULL,
        [TeamQ1] NVARCHAR(50) NULL,
        [TeamQ2] NVARCHAR(10) NULL,
        [TeamQ3] NVARCHAR(10) NULL,
        [TeamQ4] NVARCHAR(10) NULL,
        [TeamQ5] NVARCHAR(1000) NULL,
        [TeamQ6] NVARCHAR(1000) NULL,
        [SolutionQ1] NVARCHAR(50) NULL,
        [SolutionQ2] NVARCHAR(10) NULL,
        [SolutionQ3] NVARCHAR(10) NULL,
        [SolutionQ4] NVARCHAR(50) NULL,
        [SolutionQ5] NVARCHAR(1000) NULL,
        [SolutionQ6] NVARCHAR(1000) NULL,
        [StatusSolicitacao] INT NOT NULL CONSTRAINT [DF_HUBOpportunities_StatusSolicitacao] DEFAULT (1),
        [ModificadoPorEmail] NVARCHAR(255) NULL,
        [DataSubmissao] DATETIME2(3) NULL,
        [ExclusaoLogica] BIT NOT NULL CONSTRAINT [DF_HUBOpportunities_ExclusaoLogica] DEFAULT (0),
        [CreatedDate] DATETIME2(3) NOT NULL CONSTRAINT [DF_HUBOpportunities_CreatedDate] DEFAULT (SYSUTCDATETIME()),
        [ModifiedDate] DATETIME2(3) NULL,
        CONSTRAINT [PK_HUBOpportunities] PRIMARY KEY CLUSTERED ([Id])
    );
END
GO

/* Índices da listagem: só quando CriadoPorEmail tem tamanho definido (tabela criada antes deste script pode ter NVARCHAR(MAX)) */
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('HUB.HUBOpportunities') AND name = 'CriadoPorEmail' AND max_length = -1)
    PRINT 'HUB.HUBOpportunities.CriadoPorEmail é NVARCHAR(MAX) neste banco: índices da listagem não criados (a listagem funciona sem eles).';
ELSE
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_HUBOpportunities_Listagem' AND object_id = OBJECT_ID('HUB.HUBOpportunities'))
        CREATE NONCLUSTERED INDEX [IX_HUBOpportunities_Listagem]
            ON [HUB].[HUBOpportunities] ([ExclusaoLogica], [CriadoPorEmail], [StatusSolicitacao]) INCLUDE ([ModifiedDate], [CreatedDate]);
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_HUBOpportunities_CriadoPorEmail' AND object_id = OBJECT_ID('HUB.HUBOpportunities'))
        CREATE NONCLUSTERED INDEX [IX_HUBOpportunities_CriadoPorEmail]
            ON [HUB].[HUBOpportunities] ([CriadoPorEmail]) INCLUDE ([ExclusaoLogica], [StatusSolicitacao]);
END
GO

/* Colunas das mudanças (mesmas da MUD-24, MUD-85, MUD-75 e MUD-87 a MUD-91): ambiente novo ou parcial sai com todas;
   rodar depois os scripts de mudança não altera nada */
IF COL_LENGTH('HUB.HUBOpportunities', 'UtilizarDrmsExistente') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [UtilizarDrmsExistente] NVARCHAR(255) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'NumeroCaseDrms') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [NumeroCaseDrms] NVARCHAR(50) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'StatusBck') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusBck] NVARCHAR(255) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'ClientesAdicionaisJson') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [ClientesAdicionaisJson] NVARCHAR(MAX) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'PesquisasAdicionaisJson') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [PesquisasAdicionaisJson] NVARCHAR(MAX) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'JupiterOpportunityId') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [JupiterOpportunityId] NVARCHAR(50) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'StatusDesc') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusDesc] NVARCHAR(50) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'StatusSrm') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusSrm] NVARCHAR(50) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'StatusDccs') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusDccs] NVARCHAR(50) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'StatusPmr') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusPmr] NVARCHAR(50) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'StatusDrms') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusDrms] NVARCHAR(50) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'StatusProposta') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusProposta] NVARCHAR(50) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'StatusPaf') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusPaf] NVARCHAR(50) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'StatusEngagement') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [StatusEngagement] NVARCHAR(50) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'ResponsavelCelulaAlteradoPor') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [ResponsavelCelulaAlteradoPor] NVARCHAR(255) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'ResponsavelCelulaAlteradoEm') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [ResponsavelCelulaAlteradoEm] DATETIME2 NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'ResponsavelCSCAlteradoPor') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [ResponsavelCSCAlteradoPor] NVARCHAR(255) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'ResponsavelCSCAlteradoEm') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [ResponsavelCSCAlteradoEm] DATETIME2 NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'MotivoEncerramento') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [MotivoEncerramento] NVARCHAR(255) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'ComentarioEncerramento') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [ComentarioEncerramento] NVARCHAR(2000) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'BillingArrangementJson') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [BillingArrangementJson] NVARCHAR(MAX) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'ExpectedFrameworkAmount') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [ExpectedFrameworkAmount] DECIMAL(18,2) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'FrameworkStartDate') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [FrameworkStartDate] DATE NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'FrameworkEndDate') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [FrameworkEndDate] DATE NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'FrameworkParentOpportunity') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [FrameworkParentOpportunity] NVARCHAR(255) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'RecurringAnos') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [RecurringAnos] INT NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'RecurringValoresJson') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [RecurringValoresJson] NVARCHAR(MAX) NULL;
IF COL_LENGTH('HUB.HUBOpportunities', 'Competidor') IS NULL ALTER TABLE [HUB].[HUBOpportunities] ADD [Competidor] NVARCHAR(255) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunities_BillingArrangementJson')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunities] ADD CONSTRAINT [CK_HUBOpportunities_BillingArrangementJson]
          CHECK ([BillingArrangementJson] IS NULL OR (LEFT([BillingArrangementJson], 1) = N''['' AND RIGHT([BillingArrangementJson], 1) = N'']''));');
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunities_ClientesAdicionaisJson')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunities] ADD CONSTRAINT [CK_HUBOpportunities_ClientesAdicionaisJson]
          CHECK ([ClientesAdicionaisJson] IS NULL OR (LEFT([ClientesAdicionaisJson], 1) = N''['' AND RIGHT([ClientesAdicionaisJson], 1) = N'']''));');
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunities_RecurringValoresJson')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunities] ADD CONSTRAINT [CK_HUBOpportunities_RecurringValoresJson]
          CHECK ([RecurringValoresJson] IS NULL OR (LEFT([RecurringValoresJson], 1) = N''['' AND RIGHT([RecurringValoresJson], 1) = N'']''));');
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunities_PesquisasAdicionaisJson')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunities] ADD CONSTRAINT [CK_HUBOpportunities_PesquisasAdicionaisJson]
          CHECK ([PesquisasAdicionaisJson] IS NULL OR (LEFT([PesquisasAdicionaisJson], 1) = N''['' AND RIGHT([PesquisasAdicionaisJson], 1) = N'']''));');
GO

IF OBJECT_ID('HUB.HUBOpportunitySplit', 'U') IS NULL
BEGIN
    CREATE TABLE [HUB].[HUBOpportunitySplit]
    (
        [Id] BIGINT IDENTITY(1,1) NOT NULL,
        [HUBOpportunityId] BIGINT NOT NULL,
        [Ordem] INT NOT NULL,
        [AreAssetsInvolved] NVARCHAR(50) NULL,
        [IncludesGrowthPlatforms] NVARCHAR(50) NULL,
        [SplitLeaderNome] NVARCHAR(255) NULL,
        [SplitLeaderEmail] NVARCHAR(255) NULL,
        [SplitManagerNome] NVARCHAR(255) NULL,
        [SplitManagerEmail] NVARCHAR(255) NULL,
        [MemberFirm] NVARCHAR(100) NULL,
        [SplitAmount] DECIMAL(18,2) NULL,
        [SplitGeography] NVARCHAR(100) NULL,
        [SplitAmountUsd] DECIMAL(18,2) NULL,
        [ClientServiceLevel1] NVARCHAR(255) NULL,
        [SplitPercentage] DECIMAL(5,2) NULL,
        [ClientServiceLevel2] NVARCHAR(255) NULL,
        [GlobalRegionalDeliveryCenter] NVARCHAR(255) NULL,
        [ClientServiceLevel3] NVARCHAR(255) NULL,
        [ClientServiceLevel4] NVARCHAR(255) NULL,
        [LocalClientServiceLevel5] NVARCHAR(255) NULL,
        [LocalClientServiceLevel6] NVARCHAR(255) NULL,
        [LocalClientServiceLevel] NVARCHAR(255) NULL,
        [LocalBusiness] NVARCHAR(255) NULL,
        [ContractingEntity] NVARCHAR(255) NULL,
        [OfficeLocation] NVARCHAR(255) NULL,
        [AdvisePercent] DECIMAL(5,2) NULL,
        [AdviseAmount] DECIMAL(18,2) NULL,
        [ImplementPercent] DECIMAL(5,2) NULL,
        [ImplementAmount] DECIMAL(18,2) NULL,
        [OperatePercent] DECIMAL(5,2) NULL,
        [OperateAmount] DECIMAL(18,2) NULL,
        [NonRecurringAmount] DECIMAL(18,2) NULL,
        [RecurringAmountPerYear] DECIMAL(18,2) NULL,
        [RecurringAmount] DECIMAL(18,2) NULL,
        [ContingentAmount] DECIMAL(18,2) NULL,
        [CrossBusinessOfferingJson] NVARCHAR(MAX) NULL,
        [ExternalSubcontractorJson] NVARCHAR(MAX) NULL,
        [GrowthPlatformsJson] NVARCHAR(MAX) NULL,
        [AssetJson] NVARCHAR(MAX) NULL,
        [CreatedDate] DATETIME2(3) NOT NULL CONSTRAINT [DF_HUBOpportunitySplit_CreatedDate] DEFAULT (SYSUTCDATETIME()),
        [ModifiedDate] DATETIME2(3) NULL,
        CONSTRAINT [PK_HUBOpportunitySplit] PRIMARY KEY CLUSTERED ([Id]),
        CONSTRAINT [FK_HUBOpportunitySplit_HUBOpportunities] FOREIGN KEY ([HUBOpportunityId])
            REFERENCES [HUB].[HUBOpportunities] ([Id]) ON DELETE CASCADE
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_HUBOpportunitySplit_Opportunity' AND object_id = OBJECT_ID('HUB.HUBOpportunitySplit'))
    CREATE INDEX [IX_HUBOpportunitySplit_Opportunity] ON [HUB].[HUBOpportunitySplit] ([HUBOpportunityId], [Ordem]);
GO

/* Coleções da split (mesmas da MUD-55) e Access Type (MUD-92): split criada antes delas recebe as colunas e as restrições */
IF COL_LENGTH('HUB.HUBOpportunitySplit', 'AccessType') IS NULL ALTER TABLE [HUB].[HUBOpportunitySplit] ADD [AccessType] NVARCHAR(50) NULL;
IF COL_LENGTH('HUB.HUBOpportunitySplit', 'CrossBusinessOfferingJson') IS NULL ALTER TABLE [HUB].[HUBOpportunitySplit] ADD [CrossBusinessOfferingJson] NVARCHAR(MAX) NULL;
IF COL_LENGTH('HUB.HUBOpportunitySplit', 'ExternalSubcontractorJson') IS NULL ALTER TABLE [HUB].[HUBOpportunitySplit] ADD [ExternalSubcontractorJson] NVARCHAR(MAX) NULL;
IF COL_LENGTH('HUB.HUBOpportunitySplit', 'GrowthPlatformsJson') IS NULL ALTER TABLE [HUB].[HUBOpportunitySplit] ADD [GrowthPlatformsJson] NVARCHAR(MAX) NULL;
IF COL_LENGTH('HUB.HUBOpportunitySplit', 'AssetJson') IS NULL ALTER TABLE [HUB].[HUBOpportunitySplit] ADD [AssetJson] NVARCHAR(MAX) NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunitySplit_CrossBusinessOfferingJson')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunitySplit] ADD CONSTRAINT [CK_HUBOpportunitySplit_CrossBusinessOfferingJson]
          CHECK ([CrossBusinessOfferingJson] IS NULL OR (LEFT([CrossBusinessOfferingJson], 1) = N''['' AND RIGHT([CrossBusinessOfferingJson], 1) = N'']''));');
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunitySplit_ExternalSubcontractorJson')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunitySplit] ADD CONSTRAINT [CK_HUBOpportunitySplit_ExternalSubcontractorJson]
          CHECK ([ExternalSubcontractorJson] IS NULL OR (LEFT([ExternalSubcontractorJson], 1) = N''['' AND RIGHT([ExternalSubcontractorJson], 1) = N'']''));');
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunitySplit_GrowthPlatformsJson')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunitySplit] ADD CONSTRAINT [CK_HUBOpportunitySplit_GrowthPlatformsJson]
          CHECK ([GrowthPlatformsJson] IS NULL OR (LEFT([GrowthPlatformsJson], 1) = N''['' AND RIGHT([GrowthPlatformsJson], 1) = N'']''));');
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_HUBOpportunitySplit_AssetJson')
    EXEC (N'ALTER TABLE [HUB].[HUBOpportunitySplit] ADD CONSTRAINT [CK_HUBOpportunitySplit_AssetJson]
          CHECK ([AssetJson] IS NULL OR (LEFT([AssetJson], 1) = N''['' AND RIGHT([AssetJson], 1) = N'']''));');
GO

IF OBJECT_ID('HUB.ERSOpcoesEscolha', 'U') IS NULL
BEGIN
    CREATE TABLE [HUB].[ERSOpcoesEscolha]
    (
        [Id]                   BIGINT IDENTITY(1,1) NOT NULL,
        [Lista]                NVARCHAR(100) NOT NULL,
        [Campo]                NVARCHAR(200) NOT NULL,
        [NomeInterno]          NVARCHAR(200) NOT NULL,
        [ColunaTabela]         NVARCHAR(200) NULL,
        [TipoCampo]            NVARCHAR(30)  NOT NULL,
        [Obrigatorio]          BIT NOT NULL CONSTRAINT [DF_ERSOpcoesEscolha_Obrigatorio] DEFAULT (0),
        [ValorPadrao]          NVARCHAR(400) NULL,
        [PermitePreenchimento] BIT NOT NULL CONSTRAINT [DF_ERSOpcoesEscolha_PermitePreenchimento] DEFAULT (0),
        [Ordem]                INT NOT NULL,
        [Opcao]                NVARCHAR(400) NOT NULL,
        [OpcaoPai]             NVARCHAR(400) NULL,
        CONSTRAINT [PK_ERSOpcoesEscolha] PRIMARY KEY CLUSTERED ([Id])
    );
    CREATE NONCLUSTERED INDEX [IX_ERSOpcoesEscolha_NomeInterno] ON [HUB].[ERSOpcoesEscolha] ([NomeInterno]) INCLUDE ([Opcao], [Ordem]);
END
GO

IF OBJECT_ID('HUB.ServiceLineL3', 'U') IS NULL
BEGIN
    CREATE TABLE [HUB].[ServiceLineL3]
    (
        [Id]            BIGINT IDENTITY(1,1) NOT NULL,
        [SharePointId]  INT NOT NULL,
        [ServiceLineL3] NVARCHAR(255) NULL,
        CONSTRAINT [PK_ServiceLineL3] PRIMARY KEY CLUSTERED ([Id])
    );
END
GO

IF OBJECT_ID('HUB.ServiceLineL4', 'U') IS NULL
BEGIN
    CREATE TABLE [HUB].[ServiceLineL4]
    (
        [Id]            BIGINT IDENTITY(1,1) NOT NULL,
        [SharePointId]  INT NOT NULL,
        [ServiceLineL3] NVARCHAR(255) NULL,
        [ServiceLineL4] NVARCHAR(255) NULL,
        CONSTRAINT [PK_ServiceLineL4] PRIMARY KEY CLUSTERED ([Id])
    );
    CREATE NONCLUSTERED INDEX [IX_ServiceLineL4_ServiceLineL3] ON [HUB].[ServiceLineL4] ([ServiceLineL3]);
END
GO

IF OBJECT_ID('HUB.ServiceLineL5', 'U') IS NULL
BEGIN
    CREATE TABLE [HUB].[ServiceLineL5]
    (
        [Id]            BIGINT IDENTITY(1,1) NOT NULL,
        [SharePointId]  INT NOT NULL,
        [ServiceLineL4] NVARCHAR(255) NULL,
        [ServiceLineL5] NVARCHAR(255) NULL,
        CONSTRAINT [PK_ServiceLineL5] PRIMARY KEY CLUSTERED ([Id])
    );
    CREATE NONCLUSTERED INDEX [IX_ServiceLineL5_ServiceLineL4] ON [HUB].[ServiceLineL5] ([ServiceLineL4]);
END
GO

/* Conferência: as quatro tabelas e o total de colunas de cada uma */
SELECT t.Tabela, COUNT(c.column_id) AS Colunas
FROM (VALUES ('HUB.HUBOpportunities'), ('HUB.HUBOpportunitySplit'), ('HUB.ERSOpcoesEscolha'), ('HUB.ServiceLineL3'), ('HUB.ServiceLineL4'), ('HUB.ServiceLineL5')) t (Tabela)
LEFT JOIN sys.columns c ON c.object_id = OBJECT_ID(t.Tabela)
GROUP BY t.Tabela ORDER BY t.Tabela;
GO
