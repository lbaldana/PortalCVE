namespace DataEntry.Client.Application.DTOs
{
    public class ClientWorkflowResultDto
    {
        public int IntegrationControlId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public bool CanTrack { get; set; }
        public List<ClientPropertiesChangeDto>? Changes { get; set; }
        public string? TicketNumber { get; set; }
    }

}
