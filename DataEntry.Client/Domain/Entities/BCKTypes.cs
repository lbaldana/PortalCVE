using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Tipos de BCK (Business Continuity & Key Personnel)
    /// Valores: Auditoria e Não Auditoria
    /// </summary>
    [Table("BCKTypes", Schema = "Client")]
    public class BCKTypes
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do tipo de BCK
        /// </summary>
        [Key]
        public int BCKTypeId { get; set; }
        
        #endregion

        #region Informações Básicas
        
        /// <summary>
        /// Nome do tipo de BCK (ex: "Auditoria", "Não Auditoria")
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Código do tipo de BCK (ex: "AUDIT", "NON_AUDIT")
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Code { get; set; } = string.Empty;
        
        /// <summary>
        /// Descrição detalhada do tipo de BCK
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        #endregion

        #region Status
        
        /// <summary>
        /// Indica se o tipo de BCK está ativo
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

        #region Navegação
        
        /// <summary>
        /// Coleção de BCKs que usam este tipo
        /// </summary>
        public virtual ICollection<BCK> BCKs { get; set; } = new List<BCK>();
        
        #endregion
    }
} 