using DataEntry.Opportunity.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities
{
    /// <summary>Aba KYC – BCK.</summary>
    [Table("OpportunityRequestKyc", Schema = "Opportunity")]
    public class OpportunityRequestKyc
    {
        [Key]
        public int OpportunityRequestId { get; set; }

        /// <summary>Status (texto) – somente HUB.</summary>
        [StringLength(250)]
        public string? StatusDescription { get; set; }

        /// <summary>BCK (lista) – somente HUB.</summary>
        public HubWorkflowStatusEnum? BckStatus { get; set; }

        /// <summary>Pré-preenchido com o GUP do cadastro do cliente, editável.</summary>
        [StringLength(250)]
        public string? Gup { get; set; }

        [StringLength(50)]
        public string? BckRequestNumber { get; set; }

        [Column(TypeName = "date")]
        public DateTime? BckRequestDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? BckCompletionDate { get; set; }

        public int? AnalystUserId { get; set; }

        public virtual OpportunityRequest? OpportunityRequest { get; set; }
    }
}
