namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para opções de status de cliente em dropdowns
    /// </summary>
    public class ClientStatusOptionDto
    {
        /// <summary>
        /// ID do status do cliente
        /// </summary>
        public int ClientStatusID { get; set; }

        /// <summary>
        /// Nome do status
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Código do status
        /// </summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>
        /// Descrição do status
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Cor do status para interface
        /// </summary>
        public string? Color { get; set; }

        /// <summary>
        /// Ícone do status para interface
        /// </summary>
        public string? Icon { get; set; }

        /// <summary>
        /// Indica se permite edição
        /// </summary>
        public bool AllowEdit { get; set; }

        /// <summary>
        /// Indica se permite exclusão
        /// </summary>
        public bool AllowDelete { get; set; }

        /// <summary>
        /// Indica se é status final
        /// </summary>
        public bool IsFinal { get; set; }

        /// <summary>
        /// Ordem de exibição
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// Indica se está ativo
        /// </summary>
        public bool IsActive { get; set; }
    }
}
