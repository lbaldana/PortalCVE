using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities
{
    /// <summary>Valor anual do contrato quando Recurring = Yes (um registro por ano).</summary>
    [Table("OpportunityRequestRecurringYear", Schema = "Opportunity")]
    public class OpportunityRequestRecurringYear
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OpportunityRequestRecurringYearId { get; set; }

        public int OpportunityRequestId { get; set; }

        public int YearNumber { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Amount { get; set; }

        public virtual OpportunityRequest? OpportunityRequest { get; set; }
    }

    /// <summary>Seleções múltiplas (SGO, Billing Arrangement, condições de independência).</summary>
    [Table("OpportunityRequestSelection", Schema = "Opportunity")]
    public class OpportunityRequestSelection
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OpportunityRequestSelectionId { get; set; }

        public int OpportunityRequestId { get; set; }

        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        public virtual OpportunityRequest? OpportunityRequest { get; set; }
    }

    /// <summary>KYC-BCK: clientes adicionais.</summary>
    [Table("OpportunityRequestKycClient", Schema = "Opportunity")]
    public class OpportunityRequestKycClient
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OpportunityRequestKycClientId { get; set; }

        public int OpportunityRequestId { get; set; }

        [StringLength(250)]
        public string? CompanyName { get; set; }

        public Enums.OpportunityDocumentTypeEnum? DocumentTypeId { get; set; }

        [StringLength(30)]
        public string? DocumentNumber { get; set; }

        public virtual OpportunityRequest? OpportunityRequest { get; set; }
    }

    /// <summary>KYC-BCK: pesquisas adicionais (pessoas físicas não constantes no QSA).</summary>
    [Table("OpportunityRequestKycSearch", Schema = "Opportunity")]
    public class OpportunityRequestKycSearch
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OpportunityRequestKycSearchId { get; set; }

        public int OpportunityRequestId { get; set; }

        [StringLength(250)]
        public string? FullName { get; set; }

        [StringLength(150)]
        public string? Role { get; set; }

        public virtual OpportunityRequest? OpportunityRequest { get; set; }
    }
}
