namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para opções de programa de cliente em dropdowns
    /// </summary>
    public class ClientProgramOptionDto
    {
        /// <summary>
        /// ID do programa de cliente
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome do programa de cliente
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Código do programa de cliente
        /// </summary>
        public string? Code { get; set; } = string.Empty;
    }
} 