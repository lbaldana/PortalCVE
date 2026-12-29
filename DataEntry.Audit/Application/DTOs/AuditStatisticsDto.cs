namespace DataEntry.Audit.Application.DTOs
{
    /// <summary>
    /// DTO para estatísticas de auditoria
    /// </summary>
    public class AuditStatisticsDto
    {
        public int TotalNewAccounts { get; set; }
        public int TotalAccountEdits { get; set; }
        public int TotalActions { get; set; }
        public Dictionary<string, int> ActionsByEntity { get; set; } = new();
        public Dictionary<string, int> ActionsByUser { get; set; } = new();
        public List<DateTime> ActivityTimeline { get; set; } = new();
    }
} 