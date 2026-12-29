using System.Collections.Generic;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class UserClaimsViewModel
    {
        public bool Authenticated { get; set; }
        public string UserName { get; set; }
        public List<ClaimViewModel> Claims { get; set; }
    }
}
