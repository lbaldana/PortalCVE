using DataEntry.Opportunity.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities
{
    /// <summary>
    /// Step 2 – Basic Information (+ Competidor, exibido no Step 5 – Related Details).
    /// </summary>
    [Table("OpportunityRequestBasicInfo", Schema = "Opportunity")]
    public class OpportunityRequestBasicInfo
    {
        [Key]
        public int OpportunityRequestId { get; set; }

        public int? OpportunityLeaderUserId { get; set; }

        [StringLength(250)]
        public string? OpportunityName { get; set; }

        [StringLength(2000)]
        public string? OpportunityDescription { get; set; }

        public OpportunityStageEnum? Stage { get; set; }

        /// <summary>Calculada a partir do Stage (nunca informada pelo usuário).</summary>
        [Column(TypeName = "decimal(5,2)")]
        public decimal? Probability { get; set; }

        /// <summary>
        /// Liberado após o primeiro salvamento válido em Request to Propose (RN-03).
        /// Antes disso só os estágios até Request to Propose ficam disponíveis.
        /// </summary>
        public bool AdvancedStagesUnlocked { get; set; }

        public DateTime? AdvancedStagesUnlockedAt { get; set; }

        [StringLength(50)]
        public string? SourceOfOpportunityCode { get; set; }

        public OpportunityTypeEnum? OpportunityType { get; set; }

        [StringLength(50)]
        public string? PredecessorOpportunityCode { get; set; }

        [StringLength(250)]
        public string? AccountName { get; set; }

        [StringLength(250)]
        public string? EnglishAccountName { get; set; }

        [StringLength(50)]
        public string? ClosedReasonCode { get; set; }

        [StringLength(2000)]
        public string? ClosedComments { get; set; }

        /// <summary>Competidor (Step 5 – Related Details). Obrigatório em Closed Won / Closed Lost.</summary>
        [StringLength(50)]
        public string? CompetitorCode { get; set; }

        [StringLength(10)]
        public string? ContractingCurrencyCode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? TotalGlobalOpportunityAmount { get; set; }

        public bool? IsRecurring { get; set; }

        public int? RecurringYears { get; set; }

        public bool? EligibleForRenewal { get; set; }

        [Column(TypeName = "date")]
        public DateTime? ExpectedCloseDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? ProjectStartDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? ProposalDueDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? ProjectEndDate { get; set; }

        public virtual OpportunityRequest? OpportunityRequest { get; set; }
    }
}
