using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Client.Domain.Entities
{
    /// <summary>
    /// Tipos de responsabilidade do pessoal interno da Deloitte
    /// Executive, LCSP, Client Leader, Client Risk, Company Ownership 1,2,3, etc.
    /// </summary>
    [Table("ResponsibilityType", Schema = "Client")]
    public class ResponsibilityType
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do tipo de responsabilidade
        /// </summary>
        [Key]
        public int ResponsibilityTypeID { get; set; }
        
        #endregion

        #region Dados Básicos
        
        /// <summary>
        /// Nome do tipo de responsabilidade
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Código único do tipo de responsabilidade
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;
        
        /// <summary>
        /// Descrição detalhada do tipo de responsabilidade
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        #endregion

        #region Status
        
        /// <summary>
        /// Status ativo/inativo do tipo de responsabilidade
        /// </summary>
        public bool IsActive { get; set; }
        
        #endregion

        #region Auditoria
        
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
        /// Pessoal responsável que usa este tipo de responsabilidade
        /// </summary>
        public virtual ICollection<ClientResponsiblePersonnel> ClientResponsiblePersonnel { get; set; } = new List<ClientResponsiblePersonnel>();
        
        #endregion
    }
} 