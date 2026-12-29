namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para representar mudanças entre versões de um cliente
    /// </summary>
    public class ClientChangesDto
    {
        /// <summary>
        /// ID do cliente
        /// </summary>
        public int ClientId { get; set; }

        /// <summary>
        /// Nome da empresa
        /// </summary>
        public string? CompanyName { get; set; }

        /// <summary>
        /// Indica se é uma versão editada (não original)
        /// </summary>
        public bool IsEdited { get; set; }

        /// <summary>
        /// Lista de mudanças encontradas
        /// </summary>
        public List<ClientChangeDto>? Changes { get; set; }

        /// <summary>
        /// Data da última modificação
        /// </summary>
        public DateTime? LastModified { get; set; }

        /// <summary>
        /// Informações sobre quem modificou o cliente
        /// </summary>
        public ClientChangeInfoDto? ChangeInfo { get; set; }
    }

    /// <summary>
    /// DTO para representar uma mudança específica
    /// </summary>
    public class ClientChangeDto
    {
        /// <summary>
        /// Nome do campo que foi alterado
        /// </summary>
        public string FieldName { get; set; } = string.Empty;

        /// <summary>
        /// Nome de exibição do campo
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>
        /// Valor anterior
        /// </summary>
        public string? OldValue { get; set; }

        /// <summary>
        /// Valor novo
        /// </summary>
        public string? NewValue { get; set; }

        /// <summary>
        /// Tipo de mudança (adicionado, removido, modificado)
        /// </summary>
        public ChangeType ChangeType { get; set; }

        /// <summary>
        /// Categoria do campo (dados básicos, endereço, contatos, etc.)
        /// </summary>
        public string Category { get; set; } = string.Empty;
    }

    /// <summary>
    /// Enum para tipos de mudança
    /// </summary>
    public enum ChangeType
    {
        /// <summary>
        /// Campo foi modificado
        /// </summary>
        Modified,

        /// <summary>
        /// Campo foi adicionado
        /// </summary>
        Added,

        /// <summary>
        /// Campo foi removido
        /// </summary>
        Removed
    }
}
