namespace DataEntry.Presentation.MVC.ViewModels
{

    public class CurrentBckResponseViewModel
    {
        public int BckId { get; set; }
        public bool Exists { get; set; }
        public string? Business { get; set; }
        public int BckTypeId { get; set; }
        public string? BckID_SN { get; set; }
        public DateTime? BckCreation_SN { get; set; }
        public DateTime? BckFinalization_SN { get; set; }
        public string? BckIDSN { get; set; }
    }

}
