using DataEntry.Opportunity.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Opportunity.Domain.Entities
{
    /// <summary>Anexos das etapas (um arquivo vigente por tipo). PDF/JPG/PNG até 10 MB.</summary>
    [Table("OpportunityRequestAttachment", Schema = "Opportunity")]
    public class OpportunityRequestAttachment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OpportunityRequestAttachmentId { get; set; }

        public int OpportunityRequestId { get; set; }

        public OpportunityAttachmentTypeEnum AttachmentType { get; set; }

        [StringLength(260)]
        public string FileName { get; set; } = string.Empty;

        [StringLength(100)]
        public string ContentType { get; set; } = string.Empty;

        public long SizeBytes { get; set; }

        public byte[] Content { get; set; } = Array.Empty<byte>();

        public int UploadedByUserId { get; set; }

        public DateTime UploadedAt { get; set; }
    }

    /// <summary>Rastreabilidade das consultas ao Portal de Clientes (item 3.4).</summary>
    [Table("OpportunityRequestClientLookupLog", Schema = "Opportunity")]
    public class OpportunityRequestClientLookupLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long OpportunityRequestClientLookupLogId { get; set; }

        public int? OpportunityRequestId { get; set; }

        public OpportunityDocumentTypeEnum? DocumentTypeId { get; set; }

        [StringLength(30)]
        public string? DocumentNumber { get; set; }

        [StringLength(250)]
        public string? ClientName { get; set; }

        public ClientLookupResultEnum Result { get; set; }

        [StringLength(500)]
        public string? Message { get; set; }

        /// <summary>Retorno resumido da integração (JSON).</summary>
        public string? ResponsePayload { get; set; }

        public long DurationMs { get; set; }

        public int? UserId { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    /// <summary>Listas de domínio mantidas pelo negócio (valores do Jupiter, GIP etc.).</summary>
    [Table("OpportunityLookup", Schema = "Opportunity")]
    public class OpportunityLookup
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OpportunityLookupId { get; set; }

        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        [StringLength(250)]
        public string Description { get; set; } = string.Empty;

        [StringLength(50)]
        public string? ParentCode { get; set; }

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
