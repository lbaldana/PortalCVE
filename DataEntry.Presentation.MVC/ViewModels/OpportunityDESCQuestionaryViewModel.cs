using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class OpportunityDESCQuestionaryViewModel
    {

        public long idOppDashboardIX { get; set; }

        [Display(Name = "Já obteve aprovação via SRM?")]
        public bool? HasSrmApproval { get; set; } // null until user selects; true/false thereafter

        [Display(Name = "Informar o ID do SRM")]
        [StringLength(50)]
        public string? SrmId { get; set; }

        // Optional: flag to trigger SRM initiation flow
        public bool? WantsToStartSrm { get; set; }

        // Existing fields...
        // public string DCCSPMOProposal { get; set; }



    }
}
