using DataEntry.Audit.Domain.Enums;

namespace DataEntry.Audit.Application.DTOs
{
    /// <summary>
    /// DTO para filtros de relatório de auditoria
    /// </summary>
    public class AuditReportFilterDto
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? UserId { get; set; }
        public string? EntityName { get; set; }
        public AuditAction? Action { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
} 