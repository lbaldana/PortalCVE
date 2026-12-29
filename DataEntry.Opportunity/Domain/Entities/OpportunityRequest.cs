using DataEntry.Opportunity.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities
{
    /// <summary>
    /// Solicitação de criação de oportunidade (fluxo do HUB).
    /// Raiz do agregado: contém a etapa "Dados Gerais" e referencia as demais etapas.
    /// </summary>
    [Table("OpportunityRequest", Schema = "Opportunity")]
    public class OpportunityRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OpportunityRequestId { get; set; }

        public OpportunityRequestStatusEnum Status { get; set; } = OpportunityRequestStatusEnum.Rascunho;

        /// <summary>Etapa mais avançada já liberada para o usuário.</summary>
        public OpportunityRequestStepEnum CurrentStep { get; set; } = OpportunityRequestStepEnum.DadosGerais;

        /// <summary>Etapas concluídas via "Continuar" (IDs separados por vírgula).</summary>
        [StringLength(100)]
        public string? CompletedSteps { get; set; }

        public DateTime? CompletedAt { get; set; }

        #region Controle de etapas

        public IReadOnlyCollection<OpportunityRequestStepEnum> GetCompletedSteps() =>
            (CompletedSteps ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => int.TryParse(s, out var v) ? v : 0)
                .Where(v => Enum.IsDefined(typeof(OpportunityRequestStepEnum), v))
                .Select(v => (OpportunityRequestStepEnum)v)
                .Distinct()
                .OrderBy(v => (int)v)
                .ToList();

        public void MarkStepCompleted(OpportunityRequestStepEnum step)
        {
            var steps = GetCompletedSteps().ToHashSet();
            steps.Add(step);
            CompletedSteps = string.Join(',', steps.OrderBy(s => (int)s).Select(s => (int)s));
        }

        public bool IsStepCompleted(OpportunityRequestStepEnum step) => GetCompletedSteps().Contains(step);

        #endregion

        #region Dados do Cliente

        public OpportunityDocumentTypeEnum? DocumentTypeId { get; set; }

        [StringLength(30)]
        public string? DocumentNumber { get; set; }

        [StringLength(250)]
        public string? ClientName { get; set; }

        public ClientLookupResultEnum ClientLookupResult { get; set; } = ClientLookupResultEnum.NaoConsultado;

        public DateTime? ClientLookupAt { get; set; }

        [StringLength(500)]
        public string? ClientLookupMessage { get; set; }

        /// <summary>Documento efetivamente consultado (para detectar alteração após a consulta).</summary>
        [StringLength(30)]
        public string? ClientLookupDocumentNumber { get; set; }

        /// <summary>Client.Client.ClientID retornado pelo Portal de Clientes.</summary>
        public int? PortalClientId { get; set; }

        public int? PortalOrgId { get; set; }

        [StringLength(250)]
        public string? PortalOrgName { get; set; }

        [StringLength(250)]
        public string? PortalEntityName { get; set; }

        [StringLength(30)]
        public string? PortalTaxId { get; set; }

        [StringLength(500)]
        public string? PortalAddress { get; set; }

        [StringLength(150)]
        public string? PortalCity { get; set; }

        [StringLength(50)]
        public string? PortalState { get; set; }

        [StringLength(250)]
        public string? PortalGup { get; set; }

        [StringLength(100)]
        public string? PortalClientStatus { get; set; }

        public ClientConfirmationEnum ClientConfirmation { get; set; } = ClientConfirmationEnum.Pendente;

        public int? ClientConfirmedByUserId { get; set; }

        public DateTime? ClientConfirmedAt { get; set; }

        #endregion

        #region DRMS

        public bool? UsesExistingDrms { get; set; }

        [StringLength(50)]
        public string? ExistingDrmsNumber { get; set; }

        #endregion

        #region Pessoas

        public int? GerenteSuplenteUserId { get; set; }

        public int? SalesManagerUserId { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? SalesManagerPercentage { get; set; }

        public int? SalesPartnerUserId { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? SalesPartnerPercentage { get; set; }

        [StringLength(50)]
        public string? GipCode { get; set; }

        public int? HubRiscosUserId { get; set; }

        public int? HubRiscosChangedByUserId { get; set; }

        public DateTime? HubRiscosChangedAt { get; set; }

        public int? HubFinanceUserId { get; set; }

        public int? HubFinanceChangedByUserId { get; set; }

        public DateTime? HubFinanceChangedAt { get; set; }

        #endregion

        #region Auditoria

        public int CreatedByUserId { get; set; }

        public DateTime CreatedAt { get; set; }

        public int? ModifiedByUserId { get; set; }

        public DateTime? ModifiedAt { get; set; }

        #endregion

        #region Etapas e coleções

        public virtual OpportunityRequestBasicInfo? BasicInfo { get; set; }

        public virtual OpportunityRequestSplitSettings? SplitSettings { get; set; }

        public virtual OpportunityRequestKyc? Kyc { get; set; }

        public virtual OpportunityRequestIndependence? Independence { get; set; }

        public virtual OpportunityRequestRisk? Risk { get; set; }

        public virtual OpportunityRequestBudget? Budget { get; set; }

        public virtual ICollection<OpportunityRequestSplit> Splits { get; set; } = new List<OpportunityRequestSplit>();

        public virtual ICollection<OpportunityRequestRecurringYear> RecurringYears { get; set; } = new List<OpportunityRequestRecurringYear>();

        public virtual ICollection<OpportunityRequestSelection> Selections { get; set; } = new List<OpportunityRequestSelection>();

        public virtual ICollection<OpportunityRequestKycClient> KycAdditionalClients { get; set; } = new List<OpportunityRequestKycClient>();

        public virtual ICollection<OpportunityRequestKycSearch> KycAdditionalSearches { get; set; } = new List<OpportunityRequestKycSearch>();

        #endregion
    }
}
