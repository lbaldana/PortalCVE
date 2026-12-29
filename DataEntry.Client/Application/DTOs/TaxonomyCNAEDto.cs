using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class TaxonomyCNAEDto
    {
        public int Id { get; set; }

        public string CodigoCNAE { get; set; }

        public string DescricaoCNAE { get; set; }

        public string TaxonomiaRevisada { get; set; }

        public string AjustesEfetuados { get; set; }

        public string Industria { get; set; }

        public string Setor { get; set; }

        public string Segmento { get; set; }

        public string Subsegmento { get; set; }

        public string Nome { get; set; }

        public bool FundoInvestimento { get; set; }
    }
}
