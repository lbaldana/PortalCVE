using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.PortableExecutable;

namespace DataEntry.Identity.Domain.Entities
{

    [Table("UserPrivacyPolicyAccept", Schema = "Identity")]
    public class UserPrivacyPolicyAccept
    {
        [Key]
        public int Id { get; set; }

        public int PrivacyPolicyId { get; set; }

        public int UserId { get; set; }

        public DateTime AcceptDate { get; set; }

        public string UserHost { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("PrivacyPolicyId")]
        public virtual PrivacyPolicy PrivacyPolicy { get; set; }


    }

}
