using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Identity.Domain.Entities
{
    /// <summary>
    /// Áreas da Deloitte - Organização interna dos usuários
    /// </summary>
    [Table("Area", Schema = "Identity")]
    public class Area
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único da área
        /// </summary>
        [Key]
        public int AreaID { get; set; }
        
        #endregion

        #region Informações Básicas
        
        /// <summary>
        /// Nome da área
        /// </summary>
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Código da área
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;
        
        /// <summary>
        /// Descrição da área
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        #endregion

        #region Status e Auditoria
        
        /// <summary>
        /// Indica se a área está ativa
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

        #region Propriedades de Navegação
        
        /// <summary>
        /// Coleção de usuários desta área
        /// </summary>
        public virtual ICollection<User> Users { get; set; } = new List<User>();
        
        #endregion
    }
} 