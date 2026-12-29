using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    [Table("TaxonomyCNAE", Schema = "Client")]
    public class TaxonomyCNAE
    {
        [Key]
        public int Id { get; set; }

        public string CodigoCNAE { get; set; }

        [MaxLength(255)]
        public string DescricaoCNAE { get; set; }

        [MaxLength(255)]
        public string TaxonomiaRevisada { get; set; }

        [MaxLength(255)]
        public string AjustesEfetuados { get; set; }

        [MaxLength(100)]
        public string Industria { get; set; }

        [MaxLength(100)]
        public string Setor { get; set; }

        [MaxLength(100)]
        public string Segmento { get; set; }

        [MaxLength(100)]
        public string Subsegmento { get; set; }

        [MaxLength(255)]
        public string Nome { get; set; }

        public bool FundoInvestimento { get; set; }
    }
}


