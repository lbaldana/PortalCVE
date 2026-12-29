namespace DataEntry.Presentation.MVC.ViewModels
{
    public class UserSystemProfileViewModel
    {

        public int Id { get; set; }
        public int UserId { get; set; }
        public int SystemProfileId { get; set; }

        public virtual UserViewModel? User { get; set; }

        public virtual SystemProfileViewModel? SystemProfile { get; set; }
    }
}
