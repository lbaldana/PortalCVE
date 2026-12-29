using DataEntry.Opportunity.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities
{
    /// <summary>Aba Orçamento – PAF.</summary>
    [Table("OpportunityRequestBudget", Schema = "Opportunity")]
    public class OpportunityRequestBudget
    {
        [Key]
        public int OpportunityRequestId { get; set; }

        public HubWorkflowStatusEnum? PropostaStatus { get; set; }

        public HubWorkflowStatusEnum? PafStatus { get; set; }

        public HubWorkflowStatusEnum? EngagementStatus { get; set; }

        [StringLength(50)]
        public string? PafSubmissionNumber { get; set; }

        /// <summary>Preenchido pelo HUB.</summary>
        [StringLength(50)]
        public string? EngagementNumber { get; set; }

        public ExpenseReimbursementEnum? ExpenseReimbursement { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public virtual OpportunityRequest? OpportunityRequest { get; set; }
    }
}
