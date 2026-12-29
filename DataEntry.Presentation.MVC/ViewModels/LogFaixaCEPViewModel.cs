namespace DataEntry.Presentation.MVC.ViewModels
{
    public class LogFaixaCEPViewModel
    {
        public int Id { get; set; }
        public DateTime? DataHora { get; set; }
        public string? Origem { get; set; }
        public string? CEPInformado { get; set; }
        public string? CEPAjustado { get; set; }
        public string? DocumentNumber { get; set; }
    }
}
