using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataEntry.Sync.Domain.Entities
{
    /// <summary>
    /// Tipos de status de sincronização
    /// Status de sincronização:
    /// • Pending, Processing
    /// • Synced, Error
    /// • Referenciado nos campos
    /// • DRMS, DCCS, DESC, BCK
    /// </summary>
    [Table("SyncStatusTypes", Schema = "Sync")]
    public class SyncStatusTypes
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do tipo de status de sincronização
        /// </summary>
        [Key]
        public int SyncStatusTypeID { get; set; }
        
        #endregion

        #region Informações do Tipo de Status
        
        /// <summary>
        /// Nome do tipo de status (Pending, Processing, Synced, Error)
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Código do tipo de status (PENDING, PROCESSING, SYNCED, ERROR)
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;
        
        /// <summary>
        /// Descrição detalhada do tipo de status
        /// </summary>
        [StringLength(500)]
        public string? Description { get; set; }
        
        #endregion

        #region Status e Auditoria
        
        /// <summary>
        /// Indica se o tipo de status está ativo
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