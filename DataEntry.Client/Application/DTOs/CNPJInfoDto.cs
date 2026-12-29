using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class CNPJInfoDto
    {
        public int Id { get; set; }

        public string CNPJ { get; set; }

        public string? JsonValue { get; set; }

        public string? Situation { get; set; }

        public DateTime RequestDate { get; set; }


        public DateTime? LastUpdate { get; set; }

        public DateTime? ProviderLastUpdate { get; set; }

        public string? ScrapStatus { get; set; }

        public string? ClienteUpdateStatus { get; set; }
    }
}


