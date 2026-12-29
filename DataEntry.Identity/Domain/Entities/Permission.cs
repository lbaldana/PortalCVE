using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Identity.Domain.Entities
{

    [Table("Permission", Schema = "Identity")]
    public class Permission
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Type { get; set; }

        [Required]
        [StringLength(255)]
        public string Key { get; set; } // Ex: "user.edit.email"

        [Required]
        [StringLength(1000)]
        public String Url { get; set; }


        [Required]
        public string Description { get; set; }
    }

}
