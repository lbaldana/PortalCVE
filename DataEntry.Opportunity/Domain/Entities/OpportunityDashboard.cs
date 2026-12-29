
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace DataEntry.Opportunity.Domain.Entities
{

    [Table("OpportunityDashboard", Schema = "Opportunity")]
    public class OpportunityDashboard
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IdOppDashboardIX { get; set; }

        public int? OppID { get; set; }
        public string? OpportunityJupiterID { get; set; }

        [StringLength(250)]
        public string Codigo { get; set; }

        [StringLength(250)]
        public string Projeto { get; set; }

        [StringLength(250)]
        public string Cliente { get; set; }

        [StringLength(250)]
        public string Socio { get; set; }

        [StringLength(250)]
        public string Gerente { get; set; }

        [StringLength(250)]
        public string Smartnet { get; set; }

        [StringLength(250)]
        public string DESC { get; set; }

        [StringLength(250)]
        public string DCCS { get; set; }

        [StringLength(250)]
        public string BCK { get; set; }

        [StringLength(250)]
        public string DRMS { get; set; }

        [StringLength(250)]
        public string PAF { get; set; }

        [StringLength(250)]
        public string Cotacao { get; set; }

        [StringLength(250)]
        public string Engagement { get; set; }

        [StringLength(250)]
        public string CLM { get; set; }

        [StringLength(250)]
        public string Programacao { get; set; }

        //[StringLength(250)]
        //public string DiasAtivos { get; set; }


        public string SmartnetStatus { get; set; }

        public string BCKStatus { get; set; }

        public string DRMSStatus { get; set; }

        public string PAFStatus { get; set; }

        public string EngagementStatus { get; set; }

        public string DESCStatus { get; set; }
    }


}