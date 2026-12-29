namespace DataEntry.Presentation.MVC.ViewModels
{
    public class CountryStatesSAPViewModel
    {
        public int Id { get; set; }
        public string CountryPrefix { get; set; } = string.Empty;
        public string States { get; set; } = string.Empty;
        public string StatesName { get; set; } = string.Empty;
    }
}
