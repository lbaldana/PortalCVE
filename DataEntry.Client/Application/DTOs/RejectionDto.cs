using System.ComponentModel.DataAnnotations;

namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para rejeição de solicitações de integração
    /// </summary>
    public class RejectionDto
    {
        /// <summary>
        /// Motivo obrigatório da rejeição
        /// </summary>
        [Required(ErrorMessage = "Motivo da rejeição é obrigatório")]
        [StringLength(500, ErrorMessage = "Motivo não pode exceder 500 caracteres")]
        public string Reason { get; set; } = string.Empty;

        /// <summary>
        /// Comentários adicionais opcionais
        /// </summary>
        [StringLength(1000, ErrorMessage = "Comentários não podem exceder 1000 caracteres")]
        public string? Comments { get; set; }

        /// <summary>
        /// Categoria da rejeição para relatórios
        /// </summary>
        public RejectionCategory Category { get; set; } = RejectionCategory.BusinessRules;

        /// <summary>
        /// Se o usuário pode resubmeter após correções
        /// </summary>
        public bool CanResubmit { get; set; } = true;

        /// <summary>
        /// Orientações para correção (opcional)
        /// </summary>
        [StringLength(1000, ErrorMessage = "Orientações não podem exceder 1000 caracteres")]
        public string? CorrectionGuidance { get; set; }
    }

    /// <summary>
    /// Categorias de rejeição para classificação
    /// </summary>
    public enum RejectionCategory
    {
        /// <summary>
        /// Violação de regras de negócio
        /// </summary>
        BusinessRules,

        /// <summary>
        /// Dados incompletos ou inválidos
        /// </summary>
        DataQuality,

        /// <summary>
        /// Falta de documentação ou justificativa
        /// </summary>
        Documentation,

        /// <summary>
        /// Duplicação ou conflito
        /// </summary>
        Conflict,

        /// <summary>
        /// Não autorizado ou fora de escopo
        /// </summary>
        Authorization,

        /// <summary>
        /// Outras razões
        /// </summary>
        Other
    }
}