using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public  class TaxonomyCNAESearchRequestDto
    {
        public string Industria { get; set; }

        public string Setor { get; set; }

        public string Subsegmento { get; set; }
    }
}
