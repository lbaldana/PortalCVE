using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class BCKApprovalHistoryDto
    {
        public int BCKApprovalHistoryId { get; set; }
        public int DocumentTypeId { get; set; }
        public int DocumentTypeNumber { get; set; }
        public int UserId { get; set; }
        public int ClientId { get; set; }
        public int BCKId { get; set; }
        public int ApprovalStatusId { get; set; }
        public string? ReasonReject { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
