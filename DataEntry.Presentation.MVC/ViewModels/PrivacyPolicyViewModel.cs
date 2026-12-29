namespace DataEntry.Presentation.MVC.ViewModels
{
    public class PrivacyPolicyViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public int CreateUserId { get; set; }
        public bool Active { get; set; }

        public virtual UserViewModel? User { get; set; }


    }
}
