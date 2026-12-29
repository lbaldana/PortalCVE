using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities
{
    /// <summary>
    /// Step 3 – Split Information: dados por oportunidade (Framework Agreement, Access Type, TAG).
    /// As splits em si ficam em <see cref="OpportunityRequestSplit"/>.
    /// </summary>
    [Table("OpportunityRequestSplitSettings", Schema = "Opportunity")]
    public class OpportunityRequestSplitSettings
    {
        [Key]
        public int OpportunityRequestId { get; set; }

        public bool? IsParentFramework { get; set; }

        public bool? IsChildFramework { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ExpectedFrameworkAmount { get; set; }

        [Column(TypeName = "date")]
        public DateTime? FrameworkStartDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? FrameworkEndDate { get; set; }

        [StringLength(50)]
        public string? FrameworkParentOpportunityCode { get; set; }

        /// <summary>Sempre "Default" (RN-SPLIT-17/19), inclusive quando L3 = M&amp;A.</summary>
        [StringLength(50)]
        public string AccessType { get; set; } = "Default";

        /// <summary>Usuário confirmou o Access Type na mensagem exibida quando L3 = M&amp;A.</summary>
        public bool AccessTypeConfirmed { get; set; }

        [StringLength(50)]
        public string? TagCode { get; set; }

        /// <summary>Team Member com Role "Referred By" (obrigatório quando TAG = GIP).</summary>
        public int? ReferredByUserId { get; set; }

        public virtual OpportunityRequest? OpportunityRequest { get; set; }
    }
}
