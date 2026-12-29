using System.Collections.Generic;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class ValidateUserViewModel
    {
        public bool Authenticated { get; set; }

        public int UserId { get; set; }


        public string ProfileName { get; set; }

        public int ProfileId { get; set; }
        public bool HasAcceptedLastPrivacyPolicy { get; set; }
        public List<ClaimViewModel> Claims { get; set; }

        public List<PermissionViewModel> FrontendPermissionList { get; set; }
        public List<PermissionViewModel> MenuPermissionList { get; set; }
    }
}
