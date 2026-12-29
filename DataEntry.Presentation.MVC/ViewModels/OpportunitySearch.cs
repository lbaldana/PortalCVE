using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class OpportunitySearch
    {



        [Display(Name = "Tipo de documento")]
        public string? DocumentType { get; set; } // CPF | CNPJ | NIF | null

        [Display(Name = "Número do documento")]
        public string? DocumentNumber { get; set; }

        [Display(Name = "Nome do cliente")]
        public string? EntityName { get; set; }

        [Display(Name = "Cod. Opp (Jupiter)")]
        public string? OpportunityId { get; set; }

        [Display(Name = "Engagement")]
        public string? Engagement { get; set; }


        public IEnumerable<OpportunitySearchResultViewModel> OpportunityList { get; set; }

    }
}
