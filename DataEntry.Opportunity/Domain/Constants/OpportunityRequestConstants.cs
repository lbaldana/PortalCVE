namespace DataEntry.Opportunity.Domain.Constants
{
    /// <summary>
    /// Categorias da tabela Opportunity.OpportunityLookup. As listas "conforme Jupiter"
    /// (SGO, Billing Arrangement, motivos de Closed, competidores, L1-L4 etc.) são carregadas
    /// nessa tabela para que o negócio mantenha os valores sem novo deploy.
    /// </summary>
    public static class OpportunityLookupCategory
    {
        public const string Gip = "GIP";
        public const string SourceOfOpportunity = "SOURCE_OF_OPPORTUNITY";
        public const string Sgo = "SGO";
        public const string BillingArrangement = "BILLING_ARRANGEMENT";
        public const string Currency = "CURRENCY";

        /// <summary>ParentCode = valor numérico do OpportunityStageEnum (motivos variam por tipo de Closed).</summary>
        public const string ClosedReason = "CLOSED_REASON";

        public const string Competitor = "COMPETITOR";
        public const string SplitGeography = "SPLIT_GEOGRAPHY";

        /// <summary>L1 sem pai; L2 com ParentCode = código L1; L3 → L2; L4 → L3.</summary>
        public const string L1 = "L1";
        public const string L2 = "L2";
        public const string L3 = "L3";
        public const string L4 = "L4";

        public const string LocalClientServiceLevel = "LOCAL_CLIENT_SERVICE_LEVEL";
        public const string Tag = "TAG";
        public const string AccessType = "ACCESS_TYPE";

        /// <summary>
        /// Matriz Stage × Campos obrigatórios (reunião 23/10). ParentCode = valor numérico do stage,
        /// Code = nome do campo (ver <see cref="BasicInfoFields"/>). Complementa a base fixa.
        /// </summary>
        public const string StageRequiredField = "STAGE_REQUIRED_FIELD";

        public static readonly string[] All =
        {
            Gip, SourceOfOpportunity, Sgo, BillingArrangement, Currency, ClosedReason, Competitor,
            SplitGeography, L1, L2, L3, L4, LocalClientServiceLevel, Tag, AccessType, StageRequiredField
        };
    }

    /// <summary>Categorias de seleção múltipla gravadas em OpportunityRequestSelection.</summary>
    public static class OpportunitySelectionCategory
    {
        public const string Sgo = OpportunityLookupCategory.Sgo;
        public const string BillingArrangement = OpportunityLookupCategory.BillingArrangement;
        public const string IndependenceCondition = "INDEPENDENCE_CONDITION";
    }

    /// <summary>Nomes de campo da Basic Information usados na matriz Stage × obrigatórios.</summary>
    public static class BasicInfoFields
    {
        public const string OpportunityLeader = "OpportunityLeader";
        public const string OpportunityName = "OpportunityName";
        public const string OpportunityDescription = "OpportunityDescription";
        public const string Stage = "Stage";
        public const string SourceOfOpportunity = "SourceOfOpportunity";
        public const string OpportunityType = "OpportunityType";
        public const string AccountName = "AccountName";
        public const string EnglishAccountName = "EnglishAccountName";
        public const string ContractingCurrency = "ContractingCurrency";
        public const string TotalGlobalAmount = "TotalGlobalAmount";
        public const string BillingArrangement = "BillingArrangement";
        public const string Sgo = "Sgo";
        public const string Recurring = "Recurring";
        public const string EligibleForRenewal = "EligibleForRenewal";
        public const string ExpectedCloseDate = "ExpectedCloseDate";
        public const string ProjectStartDate = "ProjectStartDate";
        public const string ProposalDueDate = "ProposalDueDate";
        public const string ProjectEndDate = "ProjectEndDate";
    }

    /// <summary>
    /// Perfis com poderes do "time do HUB" (Central de Cadastro). Administrador é a
    /// "permissão equivalente" citada no documento. IDs = Identity.SystemProfile.
    /// </summary>
    public static class HubProfiles
    {
        public const int Administrador = 1;
        public const int Executivo = 2;
        public const int CentralCadastro = 3;

        public static bool IsHub(int profileId) => profileId == CentralCadastro || profileId == Administrador;
    }

    public static class OpportunityRequestLimits
    {
        public const int DocumentNumberMaxLength = 30;
        public const int NifMaxLength = 30;
        public const int NotesMaxLength = 500;
        public const int LongTextMaxLength = 2000;
        public const int MaxRecurringYears = 30;
        public const long MaxAttachmentBytes = 10 * 1024 * 1024;
        public const int ClientLookupTimeoutSeconds = 20;

        public static readonly string[] AllowedAttachmentExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };
        public static readonly string[] AllowedAttachmentContentTypes = { "application/pdf", "image/jpeg", "image/png" };
    }
}
