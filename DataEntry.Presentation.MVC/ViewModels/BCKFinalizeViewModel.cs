using Microsoft.AspNetCore.Mvc.Rendering;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class BCKFinalizeViewModel
    {
        public int ClientId { get; set; }
        public int? BckId { get; set; }

        public List<SelectListItem> BCKBusinessTypesList { get; set; } = new ();
        public List<SelectListItem> BCKTypesList { get; set; } = new();


        public BCKViewModel BCK { get; set; } = new();

    }
}
