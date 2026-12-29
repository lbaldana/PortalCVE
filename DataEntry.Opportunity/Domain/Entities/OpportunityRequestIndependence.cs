using DataEntry.Opportunity.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities
{
    /// <summary>Aba Independência (DESC / SRM / DCCS). Condições ficam em OpportunityRequestSelection.</summary>
    [Table("OpportunityRequestIndependence", Schema = "Opportunity")]
    public class OpportunityRequestIndependence
    {
        [Key]
        public int OpportunityRequestId { get; set; }

        public HubWorkflowStatusEnum? DescStatus { get; set; }

        public HubWorkflowStatusEnum? SrmStatus { get; set; }

        public HubWorkflowStatusEnum? DccsStatus { get; set; }

        /// <summary>Usuário confirmou que "Nenhuma das condições acima se aplica".</summary>
        public bool NoConditionConfirmed { get; set; }

        public bool? ClientInDesc { get; set; }

        public int? LcspUserId { get; set; }

        [StringLength(500)]
        public string? SrmLink { get; set; }

        [StringLength(50)]
        public string? DccsNumber { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DccsStartDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DccsEndDate { get; set; }

        public int? DccsAnalystUserId { get; set; }

        [StringLength(500)]
        public string? DccsNotes { get; set; }

        public virtual OpportunityRequest? OpportunityRequest { get; set; }
    }
}
