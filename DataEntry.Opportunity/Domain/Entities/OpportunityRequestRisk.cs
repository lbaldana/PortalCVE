using DataEntry.Opportunity.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities
{
    /// <summary>Aba Risco – DRMS.</summary>
    [Table("OpportunityRequestRisk", Schema = "Opportunity")]
    public class OpportunityRequestRisk
    {
        [Key]
        public int OpportunityRequestId { get; set; }

        public HubWorkflowStatusEnum? PmrStatus { get; set; }

        public HubWorkflowStatusEnum? DrmsStatus { get; set; }

        public RiskLevelEnum? ClientRisk { get; set; }

        public RiskLevelEnum? WorkRisk { get; set; }

        /// <summary>Maior entre ClientRisk e WorkRisk (calculado).</summary>
        public RiskLevelEnum? FinalRisk { get; set; }

        [StringLength(50)]
        public string? DrmsNumber { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DrmsStartDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DrmsCompletionDate { get; set; }

        public int? DrmsAnalystUserId { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public virtual OpportunityRequest? OpportunityRequest { get; set; }
    }
}
