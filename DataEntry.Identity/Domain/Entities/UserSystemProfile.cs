using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Identity.Domain.Entities
{

    [Table("UserSystemProfile", Schema = "Identity")]
    public class UserSystemProfile
    {

        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int SystemProfileId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("SystemProfileId")]
        public virtual SystemProfile SystemProfile { get; set; }

    }

}
