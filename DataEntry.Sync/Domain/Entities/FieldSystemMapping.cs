using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Sync.Domain.Entities
{
    /// <summary>
    /// Mapeamento flexível de campos por sistema de validação
    /// Configuração dinâmica:
    /// • Mapeia campos por sistema
    /// • Client, PortalData, BCK, Opportunity
    /// • Regras de validação
    /// • Campos obrigatórios
    /// </summary>
    [Table("FieldSystemMapping", Schema = "Sync")]
    public class FieldSystemMapping
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do mapeamento de campo
        /// </summary>
        [Key]
        public int FieldMappingID { get; set; }
        
        #endregion

        #region Mapeamento
        
        /// <summary>
        /// Nome da tabela que contém o campo (Client, PortalData, BCK, Opportunity)
        /// </summary>
        [Required]
        [StringLength(100)]
        public string TableName { get; set; } = string.Empty;
        
        /// <summary>
        /// Nome do campo na tabela
        /// </summary>
        [Required]
        [StringLength(100)]
        public string FieldName { get; set; } = string.Empty;
        
        /// <summary>
        /// Sistema de destino (DRMS, DCCS, DESC, BCK)
        /// </summary>
        [Required]
        [StringLength(50)]
        public string System { get; set; } = string.Empty;
        
        #endregion

        #region Configurações
        
        /// <summary>
        /// Indica se o campo é obrigatório no sistema de destino
        /// </summary>
        public bool IsRequired { get; set; } = false;
        
        /// <summary>
        /// Regras de validação específicas do sistema
        /// </summary>
        [StringLength(1000)]
        public string? ValidationRules { get; set; }
        
        /// <summary>
        /// Descrição detalhada do mapeamento
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        #endregion

        #region Status e Auditoria
        
        /// <summary>
        /// Indica se o mapeamento está ativo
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