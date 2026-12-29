namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para opções de categoria de cliente privado em dropdowns
    /// </summary>
    public class PrivateClientCategoryOptionDto
    {
        /// <summary>
        /// ID da categoria de cliente privado
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome da categoria de cliente privado
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Código da categoria de cliente privado
        /// </summary>
        public string? Code { get; set; } = string.Empty;
    }
} 