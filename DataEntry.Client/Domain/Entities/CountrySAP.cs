using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    [Table("CountrySAP", Schema = "Client")]
    public class CountrySAP
    {
        [Key]
        public int CountryID { get; set; }

        [Required]
        [StringLength(2)]
        public string CountryPrefix { get; set; } = string.Empty;

        public int? ZipCodeLength { get; set; }

        public int? ZipCodeRule { get; set; }

        [Required]
        public bool ZipCodeRequired { get; set; } = false;

        [Required]
        [StringLength(100)]
        public string CountryName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Region { get; set; } = string.Empty;


    }
}
