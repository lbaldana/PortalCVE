using DataEntry.Notification.Domain.Enums;

namespace DataEntry.Notification.Domain.Entities
{
    /// <summary>
    /// Entidade para templates de email
    /// </summary>
    public class EmailTemplate
    {
        // Identificação Principal
        public int TemplateId { get; set; }
        public string TemplateName { get; set; } = string.Empty;
        public string TemplateCode { get; set; } = string.Empty;
        public string? Description { get; set; }

        // Conteúdo do Template
        public string Subject { get; set; } = string.Empty;
        public string? HtmlBody { get; set; }
        public string? TextBody { get; set; }
        public string? Variables { get; set; }
        public string? SampleData { get; set; }

        // Classificação
        public EmailType EmailType { get; set; }
        public string? Category { get; set; }
        public string? Tags { get; set; }

        // Configurações
        public string? FromEmail { get; set; }
        public string? FromName { get; set; }
        public string? ReplyToEmail { get; set; }
        public EmailPriority DefaultPriority { get; set; }
        public bool IsHtml { get; set; }

        // Controle e Versionamento
        public string Version { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsDefault { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }

        // Localização
        public string? Culture { get; set; }
        public string? Language { get; set; }
        public string? Region { get; set; }

        // Aprovação e Workflow
        public int? ApprovedByUserId { get; set; }
        public string? ApprovedByUserName { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? ApprovalComments { get; set; }
        public bool RequiresApproval { get; set; }

        // Estatísticas de Uso
        public int UsageCount { get; set; }
        public DateTime? LastUsedDate { get; set; }
        public int? LastUsedByUserId { get; set; }
        public string? LastUsedByUserName { get; set; }

        // Configurações de Design
        public string? CssStyles { get; set; }
        public string? HeaderTemplate { get; set; }
        public string? FooterTemplate { get; set; }
        public string? ThemeColor { get; set; }
        public string? LogoUrl { get; set; }

        // Metadados
        public string? SourceSystem { get; set; }
        public string? CreatedBySystem { get; set; }
        public string? Environment { get; set; }

        // Auditoria
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int CreatedByUserId { get; set; }
        public string CreatedByUserName { get; set; } = string.Empty;
        public int? LastModifiedUserId { get; set; }
        public string? LastModifiedUserName { get; set; }
    }
} 