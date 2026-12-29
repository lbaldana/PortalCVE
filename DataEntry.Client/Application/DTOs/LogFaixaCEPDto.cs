using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class LogFaixaCEPDto
    {
        public int Id { get; set; }
        public DateTime? DataHora { get; set; }
        public string? Origem { get; set; }
        public string? CEPInformado { get; set; }
        public string? CEPAjustado { get; set; }
        public string? DocumentNumber { get; set; }
    }
}
