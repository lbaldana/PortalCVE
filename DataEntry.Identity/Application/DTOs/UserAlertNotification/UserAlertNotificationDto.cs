using DataEntry.Identity.Domain.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Application.DTOs
{
    public class UserAlertNotificationDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public String Body { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }

        public DateTime? ReadDate { get; set; }

        public int? UserSenderId { get; set; }

        public int? UserRecipientId { get; set; }

        public virtual UserDto? UserSender { get; set; }

        
        public virtual UserDto? UserRecipient { get; set; }




    }
}


