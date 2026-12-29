namespace DataEntry.Presentation.MVC.ViewModels
{
    public class SystemProfilePermissionViewModel
    {
        public int Id { get; set; }

        public int SystemProfileId { get; set; }

        public int PermissionId { get; set; }

        public virtual SystemProfileViewModel? SystemProfile { get; set; }

        public virtual PermissionViewModel? Permission { get; set; }
    }
}
