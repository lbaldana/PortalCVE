using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Identity.Domain.Entities
{

    [Table("UserAlertNotification", Schema = "Identity")]
    public class UserAlertNotification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; }

        [Required]
        [StringLength(255)]
        public string Subject { get; set; } // Ex: "user.edit.email"

        [Required]
        [StringLength(1000)]
        public String Body { get; set; }


        [Required]
        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? ReadDate { get; set; }

        public int? UserSenderId { get; set; }

        public int? UserRecipientId { get; set; }

        [ForeignKey("UserSenderId")]
        public virtual User UserSender { get; set; }

        [ForeignKey("UserRecipientId")]
        public virtual User UserRecipient { get; set; }


    }

}
