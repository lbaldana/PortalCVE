using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Identity.Domain.Entities
{

    [Table("PrivacyPolicy", Schema = "Identity")]
    public class PrivacyPolicy
    {
        [Key]
        public int Id { get; set; }

        public string Description { get; set; }

        public DateTime CreatedDate { get; set; }

        public int CreateUserId { get; set; }

        public bool Active { get; set; }

        [ForeignKey("CreateUserId")]
        public virtual User User { get; set; }
    }
}
