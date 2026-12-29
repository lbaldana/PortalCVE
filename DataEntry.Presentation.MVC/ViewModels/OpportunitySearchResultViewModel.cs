using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class OpportunitySearchResultViewModel
    {
        public int OpportunityID { get; set; }

        [Display(Name = "OpportunityIDJupiter", Description = "Código da Oportunidade no Jupiter", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? OpportunityIDJupiter { get; set; }


        [Display(Name = "OrgName", Description = "Nome do Cliente", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? OrgName { get; set; }


        [Display(Name = "DocumentNumber", Description = "DocumentNumberDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? DocumentNumber { get; set; }

        [Display(Name = "CompanyGroup", Description = "CompanyGroupDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? Group { get; set; }

        [Display(Name = "BusinessUnit", Description = "BusinessUnitDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? BusinessUnit { get; set; }

        [Display(Name = "OpportunityName", Description = "OpportunityNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? OppDesc { get; set; }

        [Display(Name = "Partner", Description = "PartnerDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? Partner { get; set; }


        [Display(Name = "Manager", Description = "ManagerDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? Manager { get; set; }

        [Display(Name = "OppStatusDesc", Description = "OppStatusDescDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? OppStatusDesc { get; set; }

        [Display(Name = "Details", Description = "DetailsDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? Link { get; set; }
    }
}

