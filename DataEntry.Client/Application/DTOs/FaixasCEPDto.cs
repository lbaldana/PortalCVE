using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class FaixasCEPDto
    {
        public int IdFaixa { get; set; }

        public string UF { get; set; }
        public string Localidade { get; set; }
        public string CEP_Inicial { get; set; }
        public string CEP_Final { get; set; }
    }
}
