using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class ClientWorkflowStatusDto
    {
        public int IntegrationControlId { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public int SendStatusID { get; set; }
        public int ReturnStatusID { get; set; }
        public DateTime SubmittedAt { get; set; }
        public string? SubmittedBy { get; set; }
        public DateTime CurrentStatusDate { get; set; }
        public string? StatusMessage { get; set; }
        public string? TicketNumber { get; set; }
    }
}
