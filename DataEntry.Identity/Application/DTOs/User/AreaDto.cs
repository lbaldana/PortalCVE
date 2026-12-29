using System.ComponentModel.DataAnnotations;

namespace DataEntry.Application.DTOs
{
    public class AreaDto
    {
        /// <summary>
        /// Identificador único da área
        /// </summary>
        public int AreaID { get; set; }
        
        /// <summary>
        /// Nome da área
        /// </summary>
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Código da área
        /// </summary>
        public string Code { get; set; } = string.Empty;
        
        /// <summary>
        /// Descrição da área
        /// </summary>
        public string? Description { get; set; }
        
        /// <summary>
        /// Indica se a área está ativa
        /// </summary>
        public bool IsActive { get; set; } = true;
        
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
