namespace DataEntry.Presentation.MVC.ViewModels
{
    public class ClientManagementViewModel
    {
        public int ClientManagementId { get; set; }
        public int? ClientId { get; set; }
        public string TaxId { get; set; }
        public string ClientName { get; set; }
        public string UserEmail { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? ClientContentBefore { get; set; }
        public string ClientContentAfter { get; set; }
        public string? UserAcceptEmail { get; set; }
        public DateTime? UserAcceptDate { get; set; }
        public string? Comment { get; set; }
        public bool? AcceptStatus { get; set; }
        public bool ActiveStatus { get; set; }
    }
}
