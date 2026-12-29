namespace DataEntry.Integration.Application.DTOs
{
   public class ApprovalStatisticsDTO
    {
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
        public TimeSpan AverageProcessingTime { get; set; }
        public Dictionary<string, int> RequestsByType { get; set; } = new();
        public Dictionary<string, int> RequestsByStatus { get; set; } = new();
        public DateTime? PeriodStart { get; set; }
        public DateTime? PeriodEnd { get; set; }
    }
}
