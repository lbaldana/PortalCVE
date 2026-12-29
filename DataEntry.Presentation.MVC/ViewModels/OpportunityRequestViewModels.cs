namespace DataEntry.Presentation.MVC.ViewModels
{
    public class OpportunityRequestWizardViewModel
    {
        public int OpportunityRequestId { get; set; }
    }

    public class OpportunityRequestSummaryViewModel
    {
        public int OpportunityRequestId { get; set; }
        public string? ClientName { get; set; }
        public string? DocumentNumber { get; set; }
        public string? OpportunityName { get; set; }
        public int Status { get; set; }
        public string StatusLabel { get; set; } = string.Empty;
        public int CurrentStep { get; set; }
        public string CurrentStepLabel { get; set; } = string.Empty;
        public bool? UsesExistingDrms { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }

    public class AttachmentContentViewModel
    {
        public string FileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = "application/octet-stream";
        public string Base64Content { get; set; } = string.Empty;
    }
}
