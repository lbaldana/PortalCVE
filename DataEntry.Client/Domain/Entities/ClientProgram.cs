namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Entidade que representa um programa de cliente
    /// </summary>
    public class ClientProgram
    {
        /// <summary>
        /// Identificador único do programa de cliente
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nome do programa de cliente
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Descrição do programa de cliente
        /// </summary>
        public string? Description { get; set; } = string.Empty;

        /// <summary>
        /// Código do programa de cliente
        /// </summary>
        public string? Code { get; set; } = string.Empty;

        /// <summary>
        /// Indica se o programa está ativo
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Data de criação do registro
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Data da última modificação
        /// </summary>
        public DateTime ModifiedDate { get; set; }
    }
} 