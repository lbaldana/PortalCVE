using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Tipos de pessoal do BCK - Executivos que precisam de Background Check
    /// Presidente do Conselho de Administração, Conselheiro do Conselho de Administração,
    /// Presidente do Conselho Fiscal, Administrador do Conselho Fiscal,
    /// Presidente do Comitê de Auditoria, Conselheiro do Comitê de Auditoria
    /// </summary>
    [Table("BCKPersonnelTypes", Schema = "Client")]
    public class BCKPersonnelTypes
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do tipo de pessoal BCK
        /// </summary>
        [Key]
        public int BCKPersonnelTypeId { get; set; }
        
        #endregion

        #region Informações Básicas
        
        /// <summary>
        /// Nome do tipo de pessoal (ex: "Presidente do Conselho de Administração")
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Código do tipo de pessoal (ex: "PRES_CONS_ADM")
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Code { get; set; } = string.Empty;
        
        /// <summary>
        /// Descrição detalhada do tipo de pessoal
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        #endregion

        #region Status
        
        /// <summary>
        /// Indica se o tipo de pessoal está ativo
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
        /// Coleção de pessoas do BCK que usam este tipo
        /// </summary>
        public virtual ICollection<BCKPerson> BCKPeople { get; set; } = new List<BCKPerson>();
        
        #endregion
    }
} 