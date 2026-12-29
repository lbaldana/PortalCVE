using DataEntry.Client.Application.DTOs;
using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class BCKViewModel
    {
        public int Id { get; set; }
        [Display(Name = "BCKBusiness", Description = "BCKBusinessDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required]
        public string? Business { get; set; } = string.Empty;

        [Display(Name = "LastUpdate", Description = "LastUpdateDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [DataType(DataType.Text)]
        [Required]
        public DateTime? LastUpdate { get; set; }

        [Display(Name = "BCKTypeId", Description = "BCKTypeIdDescription", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        public int BCKTypeId { get; set; }
        public BCKTypesViewModel? BCKType { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        [Display(Name = "BCKID_SN", Description = "BCKID_SN", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [Required]
        public string? BCKID_SN { get; set; }

        [Display(Name = "BCKCreation_SN", Description = "BCKCreation_SN", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [DataType(DataType.Text)]
        [Required]
        public DateTime? BCKCreation_SN { get; set; }

        [Display(Name = "BCKFinalization_SN", Description = "BCKFinalization_SN", ResourceType = typeof(DataEntry.Shared.Resources.SharedResources))]
        [DataType(DataType.Text)]
        [Required]
        public DateTime? BCKFinalization_SN { get; set; }

        public int? ClientId { get; set; }

        //public List<BCKPersonViewModel> BCKPersons { get; set; }

    }
}
