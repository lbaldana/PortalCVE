using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class ClientContactViewModel
    {
        public int ClientContactID { get; set; }
        public int ClientID { get; set; }

        public int ContactsTypeID { get; set; }

        [Required]
        [StringLength(200)]
        public string ContactValue { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }


        public string? Name { get; set; }

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public bool IsPrimary { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;

        // Para o select dropdown
        public IEnumerable<SelectListItem> ContactTypes { get; set; }
    }

}
