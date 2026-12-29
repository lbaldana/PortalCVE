using DataEntry.Notification.Domain.Enums;

namespace DataEntry.Notification.Domain.Entities
{
    /// <summary>
    /// Entidade para mensagens de email
    /// </summary>
    public class EmailMessage
    {
        // Identificação Principal
        public int EmailMessageId { get; set; }
        public string MessageId { get; set; } = string.Empty;
        public string? ExternalMessageId { get; set; }

        // Informações do Email
        public string FromEmail { get; set; } = string.Empty;
        public string FromName { get; set; } = string.Empty;
        public string ToEmail { get; set; } = string.Empty;
        public string? ToName { get; set; }
        public string? CcEmails { get; set; }
        public string? BccEmails { get; set; }
        public string? ReplyToEmail { get; set; }

        // Conteúdo
        public string Subject { get; set; } = string.Empty;
        public string? HtmlBody { get; set; }
        public string? TextBody { get; set; }
        public string? AttachmentPaths { get; set; }

        // Classificação e Controle
        public EmailType EmailType { get; set; }
        public EmailPriority Priority { get; set; }
        public EmailStatus Status { get; set; }
        public string? Tags { get; set; }

        // Template
        public int? TemplateId { get; set; }
        public string? TemplateVariables { get; set; }

        // Controle de Envio
        public DateTime? ScheduledDate { get; set; }
        public DateTime? SentDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
        public DateTime? FailedDate { get; set; }

        // Retry e Controle de Falhas
        public int RetryCount { get; set; }
        public int MaxRetries { get; set; }
        public DateTime? NextRetryDate { get; set; }
        public string? ErrorMessage { get; set; }
        public string? ErrorCode { get; set; }

        // Rastreamento
        public string? TrackingId { get; set; }
        public bool IsOpened { get; set; }
        public DateTime? OpenedDate { get; set; }
        public int OpenCount { get; set; }
        public bool IsClicked { get; set; }
        public DateTime? ClickedDate { get; set; }
        public int ClickCount { get; set; }

        // Configuração de Servidor
        public string? SmtpServer { get; set; }
        public int? SmtpPort { get; set; }
        public bool? UseSsl { get; set; }
        public string? SmtpUsername { get; set; }
        public string? Environment { get; set; }

        // Contexto e Metadados
        public string? SourceSystem { get; set; }
        public string? SourceModule { get; set; }
        public string? SourceAction { get; set; }
        public int? RelatedEntityId { get; set; }
        public string? RelatedEntityType { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }

        // Configurações Adicionais
        public bool IsHtml { get; set; }
        public string? Encoding { get; set; }
        public string? Culture { get; set; }
        public string? TimeZone { get; set; }

        // Auditoria
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public int? LastModifiedUserId { get; set; }
        public string? LastModifiedUserName { get; set; }
    }
} 