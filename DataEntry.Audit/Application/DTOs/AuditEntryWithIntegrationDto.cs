using DataEntry.Audit.Domain.Enums;

namespace DataEntry.Audit.Application.DTOs
{
    /// <summary>
    /// DTO para AuditEntry com informações de integração
    /// </summary>
    public class AuditEntryWithIntegrationDto
    {
        public int Id { get; set; }
        public AuditAction Action { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public string? EntityId { get; set; }
        public int? IntegrationControlID { get; set; }
        public string TableName { get; set; } = string.Empty;
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string? ChangedProperties { get; set; }
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public DateTime Timestamp { get; set; }
        
        // Informações de integração relacionadas
        public IntegrationControlDto? IntegrationControl { get; set; }
        
        // Propriedades específicas para novos cadastros (compatibilidade)
        public string? CompanyName { get; set; }
        public string? TaxID { get; set; }
        public string? TicketNumber { get; set; }
    }
}