using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{

    public class OpportunityDashboardViewModel
    {
        public int idOppDashboardIX { get; set; }

        [Display(Name = "Código")]
        public string? OpportunityJupiterID { get; set; }

        //[Display(Name = "Código")]
        //[StringLength(250)]
        //public string? Codigo { get; set; }

        [Display(Name = "Projeto")]
        [StringLength(250)]
        public string? Projeto { get; set; }

        [Display(Name = "Cliente")]
        [StringLength(250)]
        public string? Cliente { get; set; }

        [Display(Name = "Sócio")]
        [StringLength(250)]
        public string? Socio { get; set; }

        [Display(Name = "Gerente")]
        [StringLength(250)]
        public string? Gerente { get; set; }


        [Display(Name = "")]
        public string? Empty { get; set; }

        [Display(Name = "Smartnet")]
        public string? Smartnet { get; set; }


        [Display(Name = "BCK")]
        public string? BCK { get; set; }

        [Display(Name = "DRMS")]
        public string? DRMS { get; set; }


        [Display(Name = "PAF")]
        public string? PAF { get; set; }

        [Display(Name = "DESC/SRM")]
        public string? DESC { get; set; }

        [Display(Name = "Engagement")]
        public string? Engagement { get; set; }



        [Display(Name = "CLM")]
        public string? CLM { get; set; }


        [Display(Name = "DCCS")]
        public string? DCCS { get; set; }


       

        [Display(Name = "Cotação")]
        public string? Cotacao { get; set; }

     

        [Display(Name = "Programação")]
        [StringLength(250)]
        public string? Programacao { get; set; }

        //[Display(Name = "Dias Ativos")]
        //[StringLength(250)]
        //public string? DiasAtivos { get; set; }



        public string SmartnetStatus { get; set; }

        public string BCKStatus { get; set; }

        public string DRMSStatus { get; set; }

        public string PAFStatus { get; set; }

        public string EngagementStatus { get; set; }

        public string DESCStatus { get; set; }
    }

}

