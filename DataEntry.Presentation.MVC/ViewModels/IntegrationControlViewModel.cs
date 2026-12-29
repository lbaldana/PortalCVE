using DataEntry.Audit.Application.DTOs;

namespace DataEntry.Presentation.MVC.ViewModels
{
    public class IntegrationControlViewModel
    {
        public int Id { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public int SourceEntityID { get; set; }
        public int IntegrationSequence { get; set; }
        public string? ExternalKey { get; set; }

        // Status de envio
        public IntegrationStatusDto? SendStatus { get; set; }

        // Status de retorno
        public IntegrationStatusDto? ReturnStatus { get; set; }

        public string? StatusJupiter { get; set; }

        public string? ExceptionsMsgs { get; set; }

        public int IntegrationTypeID { get; set; }
    }
}
