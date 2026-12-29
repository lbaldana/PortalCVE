using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DataEntry.Audit.Domain.Enums;

namespace DataEntry.Audit.Domain.Entities
{
    /// <summary>
    /// Entidade para armazenar logs de auditoria do sistema
    /// Monitora ações de criação, edição e exclusão de entidades
    /// </summary>
    [Table("AuditEntry", Schema = "Audit")]
    public class AuditEntry
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do log de auditoria
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        
        #endregion

        #region Informações da Ação
        
        /// <summary>
        /// Tipo da ação realizada (Create, Update, Delete)
        /// </summary>
        public AuditAction Action { get; set; }
        
        /// <summary>
        /// Nome da entidade que foi modificada
        /// </summary>
        [StringLength(100)]
        public string EntityName { get; set; } = string.Empty;
        
        /// <summary>
        /// ID da entidade que foi modificada
        /// </summary>
        [StringLength(50)]
        public string? EntityId { get; set; }
        
        /// <summary>
        /// ID do controle de integração relacionado
        /// </summary>
        public int? IntegrationControlID { get; set; }
        
        /// <summary>
        /// Nome da tabela que foi modificada
        /// </summary>
        [StringLength(100)]
        public string TableName { get; set; } = string.Empty;
        
        #endregion

        #region Dados da Modificação
        
        /// <summary>
        /// Valores antigos (JSON) - para ações de Update e Delete
        /// </summary>
        [Column(TypeName = "nvarchar(max)")]
        public string? OldValues { get; set; }
        
        /// <summary>
        /// Valores novos (JSON) - para ações de Create e Update
        /// </summary>
        [Column(TypeName = "nvarchar(max)")]
        public string? NewValues { get; set; }
        
        /// <summary>
        /// Propriedades que foram modificadas (JSON array)
        /// </summary>
        [Column(TypeName = "nvarchar(max)")]
        public string? ChangedProperties { get; set; }
        
        #endregion

        #region Informações do Usuário
        
        /// <summary>
        /// ID do usuário que realizou a ação
        /// </summary>
        public int? UserId { get; set; }
        
        /// <summary>
        /// Nome do usuário que realizou a ação
        /// </summary>
        [StringLength(200)]
        public string? UserName { get; set; }
        
        #endregion

        #region Informações do Sistema
        
        /// <summary>
        /// Data e hora da ação
        /// </summary>
        public DateTime Timestamp { get; set; }
        
        /// <summary>
        /// Informações adicionais sobre a ação
        /// </summary>
        [StringLength(1000)]
        public string? AdditionalInfo { get; set; }
        
        #endregion
    }
}