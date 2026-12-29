using DataEntry.Opportunity.Domain.Enums;

namespace DataEntry.Opportunity.Application.DTOs.OpportunityRequests
{
    #region Dados da solicitação (leitura e gravação)

    /// <summary>
    /// Estado completo da solicitação. Os campos de Dados Gerais ficam na raiz; as demais
    /// etapas em objetos aninhados. Ao salvar, o servidor só aplica os campos da etapa informada.
    /// </summary>
    public class OpportunityRequestDto
    {
        public int OpportunityRequestId { get; set; }
        public OpportunityRequestStatusEnum Status { get; set; }
        public OpportunityRequestStepEnum CurrentStep { get; set; }
        public List<OpportunityRequestStepEnum> CompletedSteps { get; set; } = new();

        #region Dados Gerais

        public OpportunityDocumentTypeEnum? DocumentTypeId { get; set; }
        public string? DocumentNumber { get; set; }
        public string? ClientName { get; set; }

        public ClientLookupResultEnum ClientLookupResult { get; set; }
        public string? ClientLookupMessage { get; set; }
        public DateTime? ClientLookupAt { get; set; }
        public string? ClientLookupDocumentNumber { get; set; }
        public PortalClientDto? PortalClient { get; set; }

        public ClientConfirmationEnum ClientConfirmation { get; set; }
        public int? ClientConfirmedByUserId { get; set; }
        public DateTime? ClientConfirmedAt { get; set; }

        public bool? UsesExistingDrms { get; set; }
        public string? ExistingDrmsNumber { get; set; }

        public int? GerenteSuplenteUserId { get; set; }
        public int? SalesManagerUserId { get; set; }
        public decimal? SalesManagerPercentage { get; set; }
        public int? SalesPartnerUserId { get; set; }
        public decimal? SalesPartnerPercentage { get; set; }
        public string? GipCode { get; set; }
        public int? HubRiscosUserId { get; set; }
        public int? HubRiscosChangedByUserId { get; set; }
        public DateTime? HubRiscosChangedAt { get; set; }
        public int? HubFinanceUserId { get; set; }
        public int? HubFinanceChangedByUserId { get; set; }
        public DateTime? HubFinanceChangedAt { get; set; }

        #endregion

        public BasicInfoDto BasicInfo { get; set; } = new();
        public List<string> Sgo { get; set; } = new();
        public List<string> BillingArrangement { get; set; } = new();
        public List<RecurringYearDto> RecurringYears { get; set; } = new();

        public SplitSettingsDto SplitSettings { get; set; } = new();
        public List<SplitDto> Splits { get; set; } = new();

        public KycDto Kyc { get; set; } = new();
        public List<KycClientDto> KycAdditionalClients { get; set; } = new();
        public List<KycSearchDto> KycAdditionalSearches { get; set; } = new();

        public IndependenceDto Independence { get; set; } = new();
        public RiskDto Risk { get; set; } = new();
        public BudgetDto Budget { get; set; } = new();

        public int CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? ModifiedByUserId { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }

    public class PortalClientDto
    {
        public int ClientId { get; set; }
        public int? OrgId { get; set; }
        public string? OrgName { get; set; }
        public string? EntityName { get; set; }
        public string? TaxId { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Gup { get; set; }
        public string? Status { get; set; }
    }

    public class BasicInfoDto
    {
        public int? OpportunityLeaderUserId { get; set; }
        public string? OpportunityName { get; set; }
        public string? OpportunityDescription { get; set; }
        public OpportunityStageEnum? Stage { get; set; }
        public decimal? Probability { get; set; }
        public bool AdvancedStagesUnlocked { get; set; }
        public string? SourceOfOpportunityCode { get; set; }
        public OpportunityTypeEnum? OpportunityType { get; set; }
        public string? PredecessorOpportunityCode { get; set; }
        public string? AccountName { get; set; }
        public string? EnglishAccountName { get; set; }
        public string? ClosedReasonCode { get; set; }
        public string? ClosedComments { get; set; }
        public string? CompetitorCode { get; set; }
        public string? ContractingCurrencyCode { get; set; }
        public decimal? TotalGlobalOpportunityAmount { get; set; }
        public bool? IsRecurring { get; set; }
        public int? RecurringYears { get; set; }
        public bool? EligibleForRenewal { get; set; }
        public DateTime? ExpectedCloseDate { get; set; }
        public DateTime? ProjectStartDate { get; set; }
        public DateTime? ProposalDueDate { get; set; }
        public DateTime? ProjectEndDate { get; set; }
    }

    public class RecurringYearDto
    {
        public int YearNumber { get; set; }
        public decimal? Amount { get; set; }
    }

    public class SplitSettingsDto
    {
        public bool? IsParentFramework { get; set; }
        public bool? IsChildFramework { get; set; }
        public decimal? ExpectedFrameworkAmount { get; set; }
        public DateTime? FrameworkStartDate { get; set; }
        public DateTime? FrameworkEndDate { get; set; }
        public string? FrameworkParentOpportunityCode { get; set; }
        public string AccessType { get; set; } = "Default";
        public bool AccessTypeConfirmed { get; set; }
        public string? TagCode { get; set; }
        public int? ReferredByUserId { get; set; }
    }

    public class SplitDto
    {
        public int? OpportunityRequestSplitId { get; set; }
        public int? SplitLeaderUserId { get; set; }
        public int? SplitManagerUserId { get; set; }
        public string? L1Code { get; set; }
        public string? L2Code { get; set; }
        public string? L3Code { get; set; }
        public string? L4Code { get; set; }
        public string? LocalClientServiceLevelCode { get; set; }
        public string? GeographyCode { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Percentage { get; set; }
        public bool? AssetsInvolved { get; set; }
        public string? AssetsDetail { get; set; }
        public bool? AllianceInvolved { get; set; }
        public string? AllianceDetail { get; set; }
    }

    public class KycDto
    {
        public string? StatusDescription { get; set; }
        public HubWorkflowStatusEnum? BckStatus { get; set; }
        public string? Gup { get; set; }
        public string? BckRequestNumber { get; set; }
        public DateTime? BckRequestDate { get; set; }
        public DateTime? BckCompletionDate { get; set; }
        public int? AnalystUserId { get; set; }
    }

    public class KycClientDto
    {
        public string? CompanyName { get; set; }
        public OpportunityDocumentTypeEnum? DocumentTypeId { get; set; }
        public string? DocumentNumber { get; set; }
    }

    public class KycSearchDto
    {
        public string? FullName { get; set; }
        public string? Role { get; set; }
    }

    public class IndependenceDto
    {
        public HubWorkflowStatusEnum? DescStatus { get; set; }
        public HubWorkflowStatusEnum? SrmStatus { get; set; }
        public HubWorkflowStatusEnum? DccsStatus { get; set; }
        public List<IndependenceConditionEnum> Conditions { get; set; } = new();
        public bool NoConditionConfirmed { get; set; }
        public bool? ClientInDesc { get; set; }
        public int? LcspUserId { get; set; }
        public string? SrmLink { get; set; }
        public string? DccsNumber { get; set; }
        public DateTime? DccsStartDate { get; set; }
        public DateTime? DccsEndDate { get; set; }
        public int? DccsAnalystUserId { get; set; }
        public string? DccsNotes { get; set; }
    }

    public class RiskDto
    {
        public HubWorkflowStatusEnum? PmrStatus { get; set; }
        public HubWorkflowStatusEnum? DrmsStatus { get; set; }
        public RiskLevelEnum? ClientRisk { get; set; }
        public RiskLevelEnum? WorkRisk { get; set; }
        public RiskLevelEnum? FinalRisk { get; set; }
        public string? DrmsNumber { get; set; }
        public DateTime? DrmsStartDate { get; set; }
        public DateTime? DrmsCompletionDate { get; set; }
        public int? DrmsAnalystUserId { get; set; }
        public string? Notes { get; set; }
    }

    public class BudgetDto
    {
        public HubWorkflowStatusEnum? PropostaStatus { get; set; }
        public HubWorkflowStatusEnum? PafStatus { get; set; }
        public HubWorkflowStatusEnum? EngagementStatus { get; set; }
        public string? PafSubmissionNumber { get; set; }
        public string? EngagementNumber { get; set; }
        public ExpenseReimbursementEnum? ExpenseReimbursement { get; set; }
        public string? Notes { get; set; }
    }

    #endregion

    #region Tela (dados de apoio)

    /// <summary>Resposta do GET: dados + tudo o que a tela precisa para aplicar as regras.</summary>
    public class OpportunityRequestViewDto
    {
        public OpportunityRequestDto Request { get; set; } = new();
        public bool IsHub { get; set; }
        public bool AllowAlphanumericCnpj { get; set; }
        public List<StepStateDto> Steps { get; set; } = new();
        public List<PersonDto> People { get; set; } = new();
        public List<AttachmentInfoDto> Attachments { get; set; } = new();
        public List<StageOptionDto> Stages { get; set; } = new();

        /// <summary>Obrigatórios da Basic Information por Stage (base + matriz configurável).</summary>
        public Dictionary<string, List<string>> RequiredFieldsByStage { get; set; } = new();

        public Dictionary<string, List<OptionDto>> HubStatusOptions { get; set; } = new();
        public bool DccsRequired { get; set; }
        public bool PmrAttachmentRequired { get; set; }
    }

    public class StepStateDto
    {
        public OpportunityRequestStepEnum Step { get; set; }
        public string Label { get; set; } = string.Empty;
        public bool Applicable { get; set; }
        public bool Completed { get; set; }
        public bool CanOpen { get; set; }

        /// <summary>Motivo exibido quando a etapa não se aplica (ex.: DRMS existente).</summary>
        public string? NotApplicableReason { get; set; }
    }

    public class StageOptionDto
    {
        public OpportunityStageEnum Stage { get; set; }
        public string Label { get; set; } = string.Empty;
        public decimal Probability { get; set; }
        public bool Enabled { get; set; }
        public bool IsClosed { get; set; }
        public bool RequiresCompetitor { get; set; }
    }

    public class OptionDto
    {
        public string Value { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }

    public class LookupItemDto
    {
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ParentCode { get; set; }
    }

    public class PersonDto
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class AttachmentInfoDto
    {
        public OpportunityAttachmentTypeEnum AttachmentType { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public int UploadedByUserId { get; set; }
        public DateTime UploadedAt { get; set; }
    }

    public class OpportunityRequestSummaryDto
    {
        public int OpportunityRequestId { get; set; }
        public string? ClientName { get; set; }
        public string? DocumentNumber { get; set; }
        public string? OpportunityName { get; set; }
        public OpportunityRequestStatusEnum Status { get; set; }
        public string StatusLabel { get; set; } = string.Empty;
        public OpportunityRequestStepEnum CurrentStep { get; set; }
        public string CurrentStepLabel { get; set; } = string.Empty;
        public bool? UsesExistingDrms { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }

    #endregion

    #region Comandos e resultados

    public class SaveStepResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public List<FieldErrorDto> Errors { get; set; } = new();

        /// <summary>Etapa para a qual a tela deve navegar após "Continuar" (null = permanecer).</summary>
        public OpportunityRequestStepEnum? NextStep { get; set; }

        public bool RequestCompleted { get; set; }
        public OpportunityRequestViewDto? View { get; set; }
    }

    public class FieldErrorDto
    {
        public string Field { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class ClientLookupRequestDto
    {
        public int? OpportunityRequestId { get; set; }
        public OpportunityDocumentTypeEnum? DocumentTypeId { get; set; }
        public string? DocumentNumber { get; set; }
        public string? ClientName { get; set; }
    }

    public class ClientLookupResultDto
    {
        public ClientLookupResultEnum Result { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool CanRetry { get; set; }
        public PortalClientDto? Client { get; set; }
        public OpportunityRequestViewDto? View { get; set; }
    }

    public enum ClientConfirmationActionEnum
    {
        /// <summary>"Confirmar que os dados da conta estão atualizados".</summary>
        Confirm = 1,

        /// <summary>"Atualizar conta": abre o formulário de atualização cadastral do Portal de Clientes.</summary>
        RequestUpdate = 2,

        /// <summary>Cliente não localizado: abre o cadastro de cliente do Portal de Clientes.</summary>
        RequestNewRegistration = 3
    }

    public class ClientConfirmationRequestDto
    {
        public ClientConfirmationActionEnum Action { get; set; }
    }

    public class ClientConfirmationResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }

        public OpportunityRequestViewDto? View { get; set; }
    }

    public class AttachmentUploadDto
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string Base64Content { get; set; } = string.Empty;
    }

    public class AttachmentContentDto
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public string Base64Content { get; set; } = string.Empty;
    }

    public class AttachmentResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public AttachmentInfoDto? Attachment { get; set; }
    }

    #endregion

    /// <summary>Usuário da requisição (cabeçalhos X-User-Id / X-User-ProfileId enviados pelo MVC).</summary>
    public sealed record OpportunityUserContext(int UserId, int ProfileId)
    {
        public bool IsHub => Domain.Constants.HubProfiles.IsHub(ProfileId);
    }

    public sealed class OpportunityRequestSettings
    {
        public bool AllowAlphanumericCnpj { get; init; }
    }
}
