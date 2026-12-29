using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    [Table("CountryStatesSAP", Schema = "Client")]
    public class CountryStatesSAP
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(2)]
        public string CountryPrefix { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string States { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string StatesName { get; set; } = string.Empty;



    }
}
