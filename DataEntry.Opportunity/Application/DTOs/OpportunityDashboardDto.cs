
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DataEntry.Opportunity.Application.DTOs
{



    public class OpportunityDashboardDto
    {
        public long IdOppDashboardIX { get; set; }

        public int? OppID { get; set; }
        public string? OpportunityJupiterID { get; set; }

  
        public string Codigo { get; set; }


        public string Projeto { get; set; }


        public string Cliente { get; set; }


        public string Socio { get; set; }


        public string Gerente { get; set; }


        public string Smartnet { get; set; }


        public string DESC { get; set; }


        public string DCCS { get; set; }


        public string BCK { get; set; }


        public string DRMS { get; set; }


        public string PAF { get; set; }


        public string Cotacao { get; set; }


        public string Engagement { get; set; }

        public string CLM { get; set; }


        public string Programacao { get; set; }


        //public string DiasAtivos { get; set; }

        public string SmartnetStatus { get; set; }

        public string BCKStatus { get; set; }

        public string DRMSStatus { get; set; }

        public string PAFStatus { get; set; }

        public string EngagementStatus { get; set; }

        public string DESCStatus { get; set; }


    }

}