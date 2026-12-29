using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities
{
    /// <summary>Uma split da oportunidade (Step 3).</summary>
    [Table("OpportunityRequestSplit", Schema = "Opportunity")]
    public class OpportunityRequestSplit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OpportunityRequestSplitId { get; set; }

        public int OpportunityRequestId { get; set; }

        public int SortOrder { get; set; }

        public int? SplitLeaderUserId { get; set; }

        public int? SplitManagerUserId { get; set; }

        [StringLength(50)]
        public string? L1Code { get; set; }

        [StringLength(50)]
        public string? L2Code { get; set; }

        [StringLength(50)]
        public string? L3Code { get; set; }

        [StringLength(50)]
        public string? L4Code { get; set; }

        [StringLength(50)]
        public string? LocalClientServiceLevelCode { get; set; }

        [StringLength(50)]
        public string? GeographyCode { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Amount { get; set; }

        /// <summary>Somente leitura: calculado pelo sistema (RN-SPLIT-08/09).</summary>
        [Column(TypeName = "decimal(9,4)")]
        public decimal? Percentage { get; set; }

        public bool? AssetsInvolved { get; set; }

        [StringLength(500)]
        public string? AssetsDetail { get; set; }

        public bool? AllianceInvolved { get; set; }

        [StringLength(500)]
        public string? AllianceDetail { get; set; }

        public virtual OpportunityRequest? OpportunityRequest { get; set; }
    }
}
