using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Entities
{
    [Table("BusinessGroupSAP", Schema = "Client")]
    public class BusinessGroupSAP
    {
        [Key]
        //[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        //[Required]
        public int YcsGrupoEmprCod { get; set; }

        //[Required]
        [StringLength(600)]
        public string? Grupo { get; set; } = string.Empty;
    }
}
