using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class ClientSearchViewModel
    {
        [Display(Name = "SmartnetJupiterIdentifier", Description = "SmartnetJupiterIdentifier", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(50)]
        public string? OrgRegNumber { get; set; }

        [Display(Name = "DocumentTypeID", Description = "DocumentTypeIDDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? DocumentType { get; set; }

        [Display(Name = "DocumentNumber", Description = "DocumentNumberDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [StringLength(20)]
        public string? DocumentNumber { get; set; }

        [Display(Name = "OrgName", Description = "OrgNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))] //razao social
        public string? OrgName { get; set; }

        [Display(Name = "EntityName", Description = "EntityNameDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))] //empresa
        public string? EntityName { get; set; }

        [Display(Name = "Status")]
        public int? StatusID { get; set; }

        [Display(Name = "Address", Description = "AddressDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public string? Address { get; set; }
    }
}
