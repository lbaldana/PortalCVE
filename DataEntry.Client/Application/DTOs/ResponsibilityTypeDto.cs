namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para tipos de responsabilidade
    /// </summary>
    public class ResponsibilityTypeDto
    {
        /// <summary>
        /// ID do tipo de responsabilidade
        /// </summary>
        public int ResponsibilityTypeID { get; set; }

        /// <summary>
        /// Nome do tipo de responsabilidade
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Código do tipo de responsabilidade
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Descrição do tipo de responsabilidade
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Status ativo/inativo
        /// </summary>
        public bool IsActive { get; set; }
    }
}
