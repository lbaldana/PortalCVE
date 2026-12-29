/* =====================================================================================
   DataEntry - Solicitação de criação de oportunidade (fluxo HUB)
   Etapas: Dados para Oportunidade (Dados Gerais, Basic Information, Split Information,
           Opportunity Details, Related Details) → KYC-BCK → Independência → Risco-DRMS
           → Orçamento-PAF
   Script idempotente. Executar no banco do DataEntry (SQL Server).
   ===================================================================================== */

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Opportunity')
    EXEC('CREATE SCHEMA [Opportunity]');
GO

/* ------------------------------------------------------------------ Raiz / Dados Gerais */
IF OBJECT_ID('[Opportunity].[OpportunityRequest]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequest]
    (
        [OpportunityRequestId]        INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_OpportunityRequest] PRIMARY KEY,
        [Status]                      INT            NOT NULL CONSTRAINT [DF_OpportunityRequest_Status] DEFAULT (1),
        [CurrentStep]                 INT            NOT NULL CONSTRAINT [DF_OpportunityRequest_CurrentStep] DEFAULT (1),
        [CompletedSteps]              NVARCHAR(100)  NULL,
        [CompletedAt]                 DATETIME2      NULL,

        [DocumentTypeId]              INT            NULL,
        [DocumentNumber]              NVARCHAR(30)   NULL,
        [ClientName]                  NVARCHAR(250)  NULL,
        [ClientLookupResult]          INT            NOT NULL CONSTRAINT [DF_OpportunityRequest_ClientLookupResult] DEFAULT (0),
        [ClientLookupAt]              DATETIME2      NULL,
        [ClientLookupMessage]         NVARCHAR(500)  NULL,
        [ClientLookupDocumentNumber]  NVARCHAR(30)   NULL,
        [PortalClientId]              INT            NULL,
        [PortalOrgId]                 INT            NULL,
        [PortalOrgName]               NVARCHAR(250)  NULL,
        [PortalEntityName]            NVARCHAR(250)  NULL,
        [PortalTaxId]                 NVARCHAR(30)   NULL,
        [PortalAddress]               NVARCHAR(500)  NULL,
        [PortalCity]                  NVARCHAR(150)  NULL,
        [PortalState]                 NVARCHAR(50)   NULL,
        [PortalGup]                   NVARCHAR(250)  NULL,
        [PortalClientStatus]          NVARCHAR(100)  NULL,
        [ClientConfirmation]          INT            NOT NULL CONSTRAINT [DF_OpportunityRequest_ClientConfirmation] DEFAULT (0),
        [ClientConfirmedByUserId]     INT            NULL,
        [ClientConfirmedAt]           DATETIME2      NULL,

        [UsesExistingDrms]            BIT            NULL,
        [ExistingDrmsNumber]          NVARCHAR(50)   NULL,

        [GerenteSuplenteUserId]       INT            NULL,
        [SalesManagerUserId]          INT            NULL,
        [SalesManagerPercentage]      DECIMAL(5,2)   NULL,
        [SalesPartnerUserId]          INT            NULL,
        [SalesPartnerPercentage]      DECIMAL(5,2)   NULL,
        [GipCode]                     NVARCHAR(50)   NULL,
        [HubRiscosUserId]             INT            NULL,
        [HubRiscosChangedByUserId]    INT            NULL,
        [HubRiscosChangedAt]          DATETIME2      NULL,
        [HubFinanceUserId]            INT            NULL,
        [HubFinanceChangedByUserId]   INT            NULL,
        [HubFinanceChangedAt]         DATETIME2      NULL,

        [CreatedByUserId]             INT            NOT NULL,
        [CreatedAt]                   DATETIME2      NOT NULL,
        [ModifiedByUserId]            INT            NULL,
        [ModifiedAt]                  DATETIME2      NULL,

        CONSTRAINT [CK_OpportunityRequest_SalesManagerPercentage] CHECK ([SalesManagerPercentage] IS NULL OR [SalesManagerPercentage] BETWEEN 0 AND 100),
        CONSTRAINT [CK_OpportunityRequest_SalesPartnerPercentage] CHECK ([SalesPartnerPercentage] IS NULL OR [SalesPartnerPercentage] BETWEEN 0 AND 100)
    );

    CREATE INDEX [IX_OpportunityRequest_CreatedByUserId] ON [Opportunity].[OpportunityRequest] ([CreatedByUserId]);
    CREATE INDEX [IX_OpportunityRequest_Status] ON [Opportunity].[OpportunityRequest] ([Status]);
    CREATE INDEX [IX_OpportunityRequest_DocumentNumber] ON [Opportunity].[OpportunityRequest] ([DocumentNumber]);
END
GO

/* ------------------------------------------------------------------ Basic Information */
IF OBJECT_ID('[Opportunity].[OpportunityRequestBasicInfo]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestBasicInfo]
    (
        [OpportunityRequestId]          INT            NOT NULL CONSTRAINT [PK_OpportunityRequestBasicInfo] PRIMARY KEY,
        [OpportunityLeaderUserId]       INT            NULL,
        [OpportunityName]               NVARCHAR(250)  NULL,
        [OpportunityDescription]        NVARCHAR(2000) NULL,
        [Stage]                         INT            NULL,
        [Probability]                   DECIMAL(5,2)   NULL,
        [AdvancedStagesUnlocked]        BIT            NOT NULL CONSTRAINT [DF_OpportunityRequestBasicInfo_Unlocked] DEFAULT (0),
        [AdvancedStagesUnlockedAt]      DATETIME2      NULL,
        [SourceOfOpportunityCode]       NVARCHAR(50)   NULL,
        [OpportunityType]               INT            NULL,
        [PredecessorOpportunityCode]    NVARCHAR(50)   NULL,
        [AccountName]                   NVARCHAR(250)  NULL,
        [EnglishAccountName]            NVARCHAR(250)  NULL,
        [ClosedReasonCode]              NVARCHAR(50)   NULL,
        [ClosedComments]                NVARCHAR(2000) NULL,
        [CompetitorCode]                NVARCHAR(50)   NULL,
        [ContractingCurrencyCode]       NVARCHAR(10)   NULL,
        [TotalGlobalOpportunityAmount]  DECIMAL(18,2)  NULL,
        [IsRecurring]                   BIT            NULL,
        [RecurringYears]                INT            NULL,
        [EligibleForRenewal]            BIT            NULL,
        [ExpectedCloseDate]             DATE           NULL,
        [ProjectStartDate]              DATE           NULL,
        [ProposalDueDate]               DATE           NULL,
        [ProjectEndDate]                DATE           NULL,
        CONSTRAINT [FK_OpportunityRequestBasicInfo_OpportunityRequest] FOREIGN KEY ([OpportunityRequestId])
            REFERENCES [Opportunity].[OpportunityRequest] ([OpportunityRequestId]) ON DELETE CASCADE
    );
END
GO

IF OBJECT_ID('[Opportunity].[OpportunityRequestRecurringYear]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestRecurringYear]
    (
        [OpportunityRequestRecurringYearId] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_OpportunityRequestRecurringYear] PRIMARY KEY,
        [OpportunityRequestId]              INT           NOT NULL,
        [YearNumber]                        INT           NOT NULL,
        [Amount]                            DECIMAL(18,2) NULL,
        CONSTRAINT [FK_OpportunityRequestRecurringYear_OpportunityRequest] FOREIGN KEY ([OpportunityRequestId])
            REFERENCES [Opportunity].[OpportunityRequest] ([OpportunityRequestId]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [IX_OpportunityRequestRecurringYear_Request_Year]
        ON [Opportunity].[OpportunityRequestRecurringYear] ([OpportunityRequestId], [YearNumber]);
END
GO

/* SGO, Billing Arrangement e condições de independência (seleção múltipla) */
IF OBJECT_ID('[Opportunity].[OpportunityRequestSelection]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestSelection]
    (
        [OpportunityRequestSelectionId] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_OpportunityRequestSelection] PRIMARY KEY,
        [OpportunityRequestId]          INT          NOT NULL,
        [Category]                      NVARCHAR(50) NOT NULL,
        [Code]                          NVARCHAR(50) NOT NULL,
        CONSTRAINT [FK_OpportunityRequestSelection_OpportunityRequest] FOREIGN KEY ([OpportunityRequestId])
            REFERENCES [Opportunity].[OpportunityRequest] ([OpportunityRequestId]) ON DELETE CASCADE
    );
    CREATE UNIQUE INDEX [IX_OpportunityRequestSelection_Request_Category_Code]
        ON [Opportunity].[OpportunityRequestSelection] ([OpportunityRequestId], [Category], [Code]);
END
GO

/* ------------------------------------------------------------------ Split Information */
IF OBJECT_ID('[Opportunity].[OpportunityRequestSplitSettings]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestSplitSettings]
    (
        [OpportunityRequestId]            INT           NOT NULL CONSTRAINT [PK_OpportunityRequestSplitSettings] PRIMARY KEY,
        [IsParentFramework]               BIT           NULL,
        [IsChildFramework]                BIT           NULL,
        [ExpectedFrameworkAmount]         DECIMAL(18,2) NULL,
        [FrameworkStartDate]              DATE          NULL,
        [FrameworkEndDate]                DATE          NULL,
        [FrameworkParentOpportunityCode]  NVARCHAR(50)  NULL,
        [AccessType]                      NVARCHAR(50)  NOT NULL CONSTRAINT [DF_OpportunityRequestSplitSettings_AccessType] DEFAULT ('Default'),
        [AccessTypeConfirmed]             BIT           NOT NULL CONSTRAINT [DF_OpportunityRequestSplitSettings_AccessTypeConfirmed] DEFAULT (0),
        [TagCode]                         NVARCHAR(50)  NULL,
        [ReferredByUserId]                INT           NULL,
        CONSTRAINT [FK_OpportunityRequestSplitSettings_OpportunityRequest] FOREIGN KEY ([OpportunityRequestId])
            REFERENCES [Opportunity].[OpportunityRequest] ([OpportunityRequestId]) ON DELETE CASCADE,
        CONSTRAINT [CK_OpportunityRequestSplitSettings_ParentChild] CHECK (NOT ([IsParentFramework] = 1 AND [IsChildFramework] = 1))
    );
END
GO

IF OBJECT_ID('[Opportunity].[OpportunityRequestSplit]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestSplit]
    (
        [OpportunityRequestSplitId]     INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_OpportunityRequestSplit] PRIMARY KEY,
        [OpportunityRequestId]          INT           NOT NULL,
        [SortOrder]                     INT           NOT NULL,
        [SplitLeaderUserId]             INT           NULL,
        [SplitManagerUserId]            INT           NULL,
        [L1Code]                        NVARCHAR(50)  NULL,
        [L2Code]                        NVARCHAR(50)  NULL,
        [L3Code]                        NVARCHAR(50)  NULL,
        [L4Code]                        NVARCHAR(50)  NULL,
        [LocalClientServiceLevelCode]   NVARCHAR(50)  NULL,
        [GeographyCode]                 NVARCHAR(50)  NULL,
        [Amount]                        DECIMAL(18,2) NULL,
        [Percentage]                    DECIMAL(9,4)  NULL,
        [AssetsInvolved]                BIT           NULL,
        [AssetsDetail]                  NVARCHAR(500) NULL,
        [AllianceInvolved]              BIT           NULL,
        [AllianceDetail]                NVARCHAR(500) NULL,
        CONSTRAINT [FK_OpportunityRequestSplit_OpportunityRequest] FOREIGN KEY ([OpportunityRequestId])
            REFERENCES [Opportunity].[OpportunityRequest] ([OpportunityRequestId]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_OpportunityRequestSplit_OpportunityRequestId] ON [Opportunity].[OpportunityRequestSplit] ([OpportunityRequestId]);
END
GO

/* ------------------------------------------------------------------ KYC - BCK */
IF OBJECT_ID('[Opportunity].[OpportunityRequestKyc]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestKyc]
    (
        [OpportunityRequestId]  INT           NOT NULL CONSTRAINT [PK_OpportunityRequestKyc] PRIMARY KEY,
        [StatusDescription]     NVARCHAR(250) NULL,
        [BckStatus]             INT           NULL,
        [Gup]                   NVARCHAR(250) NULL,
        [BckRequestNumber]      NVARCHAR(50)  NULL,
        [BckRequestDate]        DATE          NULL,
        [BckCompletionDate]     DATE          NULL,
        [AnalystUserId]         INT           NULL,
        CONSTRAINT [FK_OpportunityRequestKyc_OpportunityRequest] FOREIGN KEY ([OpportunityRequestId])
            REFERENCES [Opportunity].[OpportunityRequest] ([OpportunityRequestId]) ON DELETE CASCADE,
        CONSTRAINT [CK_OpportunityRequestKyc_Dates] CHECK ([BckCompletionDate] IS NULL OR [BckRequestDate] IS NULL OR [BckCompletionDate] >= [BckRequestDate])
    );
END
GO

IF OBJECT_ID('[Opportunity].[OpportunityRequestKycClient]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestKycClient]
    (
        [OpportunityRequestKycClientId] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_OpportunityRequestKycClient] PRIMARY KEY,
        [OpportunityRequestId]          INT           NOT NULL,
        [CompanyName]                   NVARCHAR(250) NULL,
        [DocumentTypeId]                INT           NULL,
        [DocumentNumber]                NVARCHAR(30)  NULL,
        CONSTRAINT [FK_OpportunityRequestKycClient_OpportunityRequest] FOREIGN KEY ([OpportunityRequestId])
            REFERENCES [Opportunity].[OpportunityRequest] ([OpportunityRequestId]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_OpportunityRequestKycClient_OpportunityRequestId] ON [Opportunity].[OpportunityRequestKycClient] ([OpportunityRequestId]);
END
GO

IF OBJECT_ID('[Opportunity].[OpportunityRequestKycSearch]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestKycSearch]
    (
        [OpportunityRequestKycSearchId] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_OpportunityRequestKycSearch] PRIMARY KEY,
        [OpportunityRequestId]          INT           NOT NULL,
        [FullName]                      NVARCHAR(250) NULL,
        [Role]                          NVARCHAR(150) NULL,
        CONSTRAINT [FK_OpportunityRequestKycSearch_OpportunityRequest] FOREIGN KEY ([OpportunityRequestId])
            REFERENCES [Opportunity].[OpportunityRequest] ([OpportunityRequestId]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_OpportunityRequestKycSearch_OpportunityRequestId] ON [Opportunity].[OpportunityRequestKycSearch] ([OpportunityRequestId]);
END
GO

/* ------------------------------------------------------------------ Independência */
IF OBJECT_ID('[Opportunity].[OpportunityRequestIndependence]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestIndependence]
    (
        [OpportunityRequestId]  INT           NOT NULL CONSTRAINT [PK_OpportunityRequestIndependence] PRIMARY KEY,
        [DescStatus]            INT           NULL,
        [SrmStatus]             INT           NULL,
        [DccsStatus]            INT           NULL,
        [NoConditionConfirmed]  BIT           NOT NULL CONSTRAINT [DF_OpportunityRequestIndependence_NoConditionConfirmed] DEFAULT (0),
        [ClientInDesc]          BIT           NULL,
        [LcspUserId]            INT           NULL,
        [SrmLink]               NVARCHAR(500) NULL,
        [DccsNumber]            NVARCHAR(50)  NULL,
        [DccsStartDate]         DATE          NULL,
        [DccsEndDate]           DATE          NULL,
        [DccsAnalystUserId]     INT           NULL,
        [DccsNotes]             NVARCHAR(500) NULL,
        CONSTRAINT [FK_OpportunityRequestIndependence_OpportunityRequest] FOREIGN KEY ([OpportunityRequestId])
            REFERENCES [Opportunity].[OpportunityRequest] ([OpportunityRequestId]) ON DELETE CASCADE,
        CONSTRAINT [CK_OpportunityRequestIndependence_Dates] CHECK ([DccsEndDate] IS NULL OR [DccsStartDate] IS NULL OR [DccsEndDate] >= [DccsStartDate])
    );
END
GO

/* ------------------------------------------------------------------ Risco - DRMS */
IF OBJECT_ID('[Opportunity].[OpportunityRequestRisk]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestRisk]
    (
        [OpportunityRequestId]  INT           NOT NULL CONSTRAINT [PK_OpportunityRequestRisk] PRIMARY KEY,
        [PmrStatus]             INT           NULL,
        [DrmsStatus]            INT           NULL,
        [ClientRisk]            INT           NULL,
        [WorkRisk]              INT           NULL,
        [FinalRisk]             INT           NULL,
        [DrmsNumber]            NVARCHAR(50)  NULL,
        [DrmsStartDate]         DATE          NULL,
        [DrmsCompletionDate]    DATE          NULL,
        [DrmsAnalystUserId]     INT           NULL,
        [Notes]                 NVARCHAR(500) NULL,
        CONSTRAINT [FK_OpportunityRequestRisk_OpportunityRequest] FOREIGN KEY ([OpportunityRequestId])
            REFERENCES [Opportunity].[OpportunityRequest] ([OpportunityRequestId]) ON DELETE CASCADE,
        CONSTRAINT [CK_OpportunityRequestRisk_Dates] CHECK ([DrmsCompletionDate] IS NULL OR [DrmsStartDate] IS NULL OR [DrmsCompletionDate] >= [DrmsStartDate])
    );
END
GO

/* ------------------------------------------------------------------ Orçamento - PAF */
IF OBJECT_ID('[Opportunity].[OpportunityRequestBudget]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestBudget]
    (
        [OpportunityRequestId]  INT           NOT NULL CONSTRAINT [PK_OpportunityRequestBudget] PRIMARY KEY,
        [PropostaStatus]        INT           NULL,
        [PafStatus]             INT           NULL,
        [EngagementStatus]      INT           NULL,
        [PafSubmissionNumber]   NVARCHAR(50)  NULL,
        [EngagementNumber]      NVARCHAR(50)  NULL,
        [ExpenseReimbursement]  INT           NULL,
        [Notes]                 NVARCHAR(500) NULL,
        CONSTRAINT [FK_OpportunityRequestBudget_OpportunityRequest] FOREIGN KEY ([OpportunityRequestId])
            REFERENCES [Opportunity].[OpportunityRequest] ([OpportunityRequestId]) ON DELETE CASCADE
    );
END
GO

/* ------------------------------------------------------------------ Anexos */
IF OBJECT_ID('[Opportunity].[OpportunityRequestAttachment]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestAttachment]
    (
        [OpportunityRequestAttachmentId] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_OpportunityRequestAttachment] PRIMARY KEY,
        [OpportunityRequestId]           INT            NOT NULL,
        [AttachmentType]                 INT            NOT NULL,
        [FileName]                       NVARCHAR(260)  NOT NULL,
        [ContentType]                    NVARCHAR(100)  NOT NULL,
        [SizeBytes]                      BIGINT         NOT NULL,
        [Content]                        VARBINARY(MAX) NOT NULL,
        [UploadedByUserId]               INT            NOT NULL,
        [UploadedAt]                     DATETIME2      NOT NULL,
        CONSTRAINT [FK_OpportunityRequestAttachment_OpportunityRequest] FOREIGN KEY ([OpportunityRequestId])
            REFERENCES [Opportunity].[OpportunityRequest] ([OpportunityRequestId]) ON DELETE CASCADE,
        CONSTRAINT [CK_OpportunityRequestAttachment_Size] CHECK ([SizeBytes] > 0 AND [SizeBytes] <= 10485760)
    );
    CREATE UNIQUE INDEX [IX_OpportunityRequestAttachment_Request_Type]
        ON [Opportunity].[OpportunityRequestAttachment] ([OpportunityRequestId], [AttachmentType]);
END
GO

/* ------------------------------------------------------------------ Log da consulta ao Portal de Clientes */
IF OBJECT_ID('[Opportunity].[OpportunityRequestClientLookupLog]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityRequestClientLookupLog]
    (
        [OpportunityRequestClientLookupLogId] BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_OpportunityRequestClientLookupLog] PRIMARY KEY,
        [OpportunityRequestId]                INT            NULL,
        [DocumentTypeId]                      INT            NULL,
        [DocumentNumber]                      NVARCHAR(30)   NULL,
        [ClientName]                          NVARCHAR(250)  NULL,
        [Result]                              INT            NOT NULL,
        [Message]                             NVARCHAR(500)  NULL,
        [ResponsePayload]                     NVARCHAR(MAX)  NULL,
        [DurationMs]                          BIGINT         NOT NULL,
        [UserId]                              INT            NULL,
        [CreatedAt]                           DATETIME2      NOT NULL
    );
    CREATE INDEX [IX_OpportunityRequestClientLookupLog_OpportunityRequestId] ON [Opportunity].[OpportunityRequestClientLookupLog] ([OpportunityRequestId]);
    CREATE INDEX [IX_OpportunityRequestClientLookupLog_CreatedAt] ON [Opportunity].[OpportunityRequestClientLookupLog] ([CreatedAt]);
END
GO

/* ------------------------------------------------------------------ Listas (mantidas pelo negócio) */
IF OBJECT_ID('[Opportunity].[OpportunityLookup]') IS NULL
BEGIN
    CREATE TABLE [Opportunity].[OpportunityLookup]
    (
        [OpportunityLookupId] INT IDENTITY(1,1) NOT NULL CONSTRAINT [PK_OpportunityLookup] PRIMARY KEY,
        [Category]            NVARCHAR(50)  NOT NULL,
        [Code]                NVARCHAR(50)  NOT NULL,
        [Description]         NVARCHAR(250) NOT NULL,
        [ParentCode]          NVARCHAR(50)  NULL,
        [SortOrder]           INT           NOT NULL CONSTRAINT [DF_OpportunityLookup_SortOrder] DEFAULT (0),
        [IsActive]            BIT           NOT NULL CONSTRAINT [DF_OpportunityLookup_IsActive] DEFAULT (1)
    );
    CREATE UNIQUE INDEX [IX_OpportunityLookup_Category_Parent_Code]
        ON [Opportunity].[OpportunityLookup] ([Category], [ParentCode], [Code]);
END
GO

/* Valores conhecidos a partir do documento/telas. Demais listas "conforme Jupiter"
   (SGO, Source of Opportunity, motivos de Closed, competidores, L1-L4, Geography,
   Local Client Service Level, GIP) devem ser carregadas pelo negócio nesta tabela:
     Category = ver DataEntry.Opportunity.Domain.Constants.OpportunityLookupCategory
     CLOSED_REASON: ParentCode = Stage (8 Closed Won, 9 Closed Lost, 10 Not Pursued, 11 Client Cancelled)
     L2/L3/L4: ParentCode = código do nível anterior
     STAGE_REQUIRED_FIELD: ParentCode = Stage, Code = campo (ver BasicInfoFields) – matriz da reunião de 23/10 */
MERGE [Opportunity].[OpportunityLookup] AS t
USING (VALUES
    ('BILLING_ARRANGEMENT', 'CONTINGENT_VALUE_BASED', 'Contingent Fees/Value Based Billing', NULL, 1),
    ('BILLING_ARRANGEMENT', 'FIXED_FEE',              'Fixed Fee',                           NULL, 2),
    ('BILLING_ARRANGEMENT', 'LICENSE_SUBSCRIPTION',   'License/Subscription',                NULL, 3),
    ('BILLING_ARRANGEMENT', 'NO_FEE',                 'No Fee',                              NULL, 4),
    ('BILLING_ARRANGEMENT', 'OTHER',                  'Other',                               NULL, 5),
    ('BILLING_ARRANGEMENT', 'PRO_BONO',               'Pro Bono',                            NULL, 6),
    ('BILLING_ARRANGEMENT', 'REVENUE_SHARING',        'Revenue Sharing',                     NULL, 7),
    ('BILLING_ARRANGEMENT', 'TIME_MATERIALS',         'Time & Materials',                    NULL, 8),
    ('BILLING_ARRANGEMENT', 'TIME_MATERIALS_CAP',     'Time & Materials With Cap',           NULL, 9),
    ('CURRENCY',            'BRL',                    'BRL - Brazilian Real',                NULL, 1),
    ('CURRENCY',            'USD',                    'USD - US Dollar',                     NULL, 2),
    ('CURRENCY',            'EUR',                    'EUR - Euro',                          NULL, 3),
    ('ACCESS_TYPE',         'Default',                'Default',                             NULL, 1),
    ('TAG',                 'GIP',                    'GIP',                                 NULL, 1),
    ('COMPETITOR',          'UNKNOWN',                'Unknown',                             NULL, 1)
) AS s ([Category], [Code], [Description], [ParentCode], [SortOrder])
ON t.[Category] = s.[Category] AND t.[Code] = s.[Code] AND ISNULL(t.[ParentCode], '') = ISNULL(s.[ParentCode], '')
WHEN NOT MATCHED THEN
    INSERT ([Category], [Code], [Description], [ParentCode], [SortOrder], [IsActive])
    VALUES (s.[Category], s.[Code], s.[Description], s.[ParentCode], s.[SortOrder], 1);
GO

/* ------------------------------------------------------------------ Permissões das rotas MVC
   O CustomAuthorizeFilter exige uma permissão "frontend" por rota (path sem query string).
   Concedidas aos 3 perfis (1 Administrador, 2 Executivo, 3 Central de cadastro).
   O que é exclusivo do HUB é controlado na API, por campo. */
DECLARE @Routes TABLE ([Url] NVARCHAR(1000), [Description] NVARCHAR(500));
INSERT INTO @Routes ([Url], [Description]) VALUES
    ('/OpportunityRequest',                    'Solicitação de oportunidade - lista'),
    ('/OpportunityRequest/Index',              'Solicitação de oportunidade - lista'),
    ('/OpportunityRequest/New',                'Solicitação de oportunidade - nova'),
    ('/OpportunityRequest/Wizard',             'Solicitação de oportunidade - formulário'),
    ('/OpportunityRequest/Get',                'Solicitação de oportunidade - carregar'),
    ('/OpportunityRequest/SaveStep',           'Solicitação de oportunidade - salvar etapa'),
    ('/OpportunityRequest/LookupClient',       'Solicitação de oportunidade - consultar Portal de Clientes'),
    ('/OpportunityRequest/ClientConfirmation', 'Solicitação de oportunidade - confirmar/atualizar cliente'),
    ('/OpportunityRequest/People',             'Solicitação de oportunidade - pesquisa de pessoas'),
    ('/OpportunityRequest/Lookups',            'Solicitação de oportunidade - listas'),
    ('/OpportunityRequest/UploadAttachment',   'Solicitação de oportunidade - anexar'),
    ('/OpportunityRequest/DownloadAttachment', 'Solicitação de oportunidade - baixar anexo'),
    ('/OpportunityRequest/DeleteAttachment',   'Solicitação de oportunidade - remover anexo');

INSERT INTO [Identity].[Permission] ([Type], [Key], [Url], [Description])
SELECT 'frontend', 'Page', r.[Url], r.[Description]
FROM @Routes r
WHERE NOT EXISTS (SELECT 1 FROM [Identity].[Permission] p WHERE p.[Type] = 'frontend' AND p.[Url] = r.[Url]);

INSERT INTO [Identity].[SystemProfilePermission] ([SystemProfileId], [PermissionId])
SELECT sp.[Id], p.[Id]
FROM [Identity].[Permission] p
JOIN @Routes r ON r.[Url] = p.[Url] AND p.[Type] = 'frontend'
CROSS JOIN (SELECT [Id] FROM [Identity].[SystemProfile] WHERE [Id] IN (1, 2, 3)) sp
WHERE NOT EXISTS (
    SELECT 1 FROM [Identity].[SystemProfilePermission] x
    WHERE x.[SystemProfileId] = sp.[Id] AND x.[PermissionId] = p.[Id]);
GO
