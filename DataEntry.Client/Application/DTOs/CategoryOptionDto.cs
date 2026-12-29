namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para opções de categoria em dropdowns
    /// </summary>
    public class CategoryOptionDto
    {
        /// <summary>
        /// ID da categoria
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome da categoria
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Código da categoria
        /// </summary>
        public string? Code { get; set; } = string.Empty;


    }
} 