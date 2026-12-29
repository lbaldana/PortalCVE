using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Identity.Domain.Entities
{
    /// <summary>
    /// Tipos de documentos de identificação
    /// Valores possíveis: CPF, CNPJ, NIF
    /// </summary>
    [Table("DocumentsType", Schema = "Identity")]
    public class DocumentsType
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do tipo de documento
        /// </summary>
        [Key]
        public int DocumentTypeID { get; set; }
        
        #endregion

        #region Informações Básicas
        
        /// <summary>
        /// Nome do tipo de documento (ex: "CPF", "CNPJ", "NIF")
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Código do tipo de documento (ex: "CPF", "CNPJ", "NIF")
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Code { get; set; } = string.Empty;
        
        /// <summary>
        /// Descrição detalhada do tipo de documento
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        #endregion

        #region Status
        
        /// <summary>
        /// Indica se o tipo de documento está ativo
        /// </summary>
        public bool IsActive { get; set; }
        
        #endregion

        #region Auditoria
        
        /// <summary>
        /// Data de criação do registro
        /// </summary>
        public DateTime CreatedDate { get; set; }
        
        /// <summary>
        /// Data da última modificação
        /// </summary>
        public DateTime ModifiedDate { get; set; }
        
        #endregion
    }
} 