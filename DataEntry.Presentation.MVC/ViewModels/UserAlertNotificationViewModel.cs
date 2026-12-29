using DataEntry.Application.DTOs;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class UserAlertNotificationViewModel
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


        public virtual UserViewModel? UserSender { get; set; }


        public virtual UserViewModel? UserRecipient { get; set; }
    }
}
