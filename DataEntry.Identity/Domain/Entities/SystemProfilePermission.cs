using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.PortableExecutable;

namespace DataEntry.Identity.Domain.Entities
{

    [Table("SystemProfilePermission", Schema = "Identity")]
    public class SystemProfilePermission
    {
        [Key]
        public int Id { get; set; }

        public int SystemProfileId { get; set; }

        public int PermissionId { get; set; }

        public virtual SystemProfile SystemProfile { get; set; }


        public virtual Permission Permission { get; set; }


    }

}
