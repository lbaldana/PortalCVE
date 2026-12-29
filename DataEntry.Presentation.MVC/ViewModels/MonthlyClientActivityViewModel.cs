namespace DataEntry.Presentation.MVC.ViewModels
{
    public class MonthlyClientActivityViewModel
    {
        public DateTime YearMonth { get; set; } = default!;           // ex: "2025-01"

        public string YearMonthLabel { get; set; } = default!;           // ex: "2025-01"
        public int NewCount { get; set; }                           // cadastros novos
        public int EditSmartnetCount { get; set; }                  // IsOriginal = 1
        public int EditCVECount { get; set; }                       // IsOriginal = 0
        public int EditTotal { get; set; }
    }
}
