using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.DTOs
{
    public class ClientChartReportExportDto
    {
        public int ClientID { get; set; }

        public DateTime? BackupDate { get; set; }

        public string OrgName { get; set; }

        public string TaxID { get; set; }

        public int? DocumentTypeID { get; set; }

        public int? IsSmartnetFirst { get; set; }

        public int StatusID { get; set; }

        public string StatusDescription { get; set; }

        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public string? Faixa { get; set; }

    }
}
