using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class ClientChartReportExportViewModel
    {
        // public int ClientID { get; set; }

        //public DateTime? BackupDate { get; set; }

        [DisplayName("Nome da Organização")]
        public string OrgName { get; set; }

        [DisplayName("Tax Id (CNPJ/CPF/NIF)")]
        public string TaxID { get; set; }


        //public int DocumentTypeID { get; set; }

        [DisplayName("Importado do SmartNet")]
        public int? IsSmartnetFirst { get; set; }


        //public int StatusID { get; set; }

        [DisplayName("Status")]
        public string StatusDescription { get; set; }

        //public DateTime CreatedDate { get; set; }
        //public DateTime? ModifiedDate { get; set; }

        public string? Faixa { get; set; }
    }
}
