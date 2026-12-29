using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Tipos de organização - Categorização legal
    /// LTDA, SA, MEI, EI
    /// COOP, ASSOC, FUND
    /// Outros tipos
    /// Controle ativo/inativo
    /// </summary>
    [Table("OrganizationType", Schema = "Client")]
    public class OrganizationType
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do tipo de organização
        /// </summary>
        [Key]
        public int OrganizationTypeID { get; set; }
        
        #endregion

        #region Informações do Tipo de Organização
        
        /// <summary>
        /// Nome do tipo de organização
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Código do tipo (sigla)
        /// </summary>
        [StringLength(50)]
        public string? Code { get; set; }

        /// <summary>
        /// Descrição detalhada do tipo
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        #endregion

        #region Status e Auditoria
        
        /// <summary>
        /// Indica se o tipo está ativo
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Data de criação do registro
        /// </summary>
        [Required]
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Data da última modificação
        /// </summary>
        [Required]
        public DateTime ModifiedDate { get; set; }
        
        #endregion
    }
} 