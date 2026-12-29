using System.ComponentModel.DataAnnotations;

namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para aprovação de solicitações de integração
    /// </summary>
    public class ApprovalDto
    {
        /// <summary>
        /// Comentários opcionais da aprovação
        /// </summary>
        [StringLength(1000, ErrorMessage = "Comentários não podem exceder 1000 caracteres")]
        public string? Comments { get; set; }

        /// <summary>
        /// Número do chamado ou ticket externo
        /// </summary>
        [StringLength(100, ErrorMessage = "Número do ticket não pode exceder 100 caracteres")]
        public string? TicketNumber { get; set; }

        /// <summary>
        /// Prioridade da integração (baixa, normal, alta)
        /// </summary>
        public string? Priority { get; set; } = "normal";

        /// <summary>
        /// Data prevista para processamento
        /// </summary>
        public DateTime? ScheduledProcessingDate { get; set; }
    }
}