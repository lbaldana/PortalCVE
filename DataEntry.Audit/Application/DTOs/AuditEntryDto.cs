using DataEntry.Audit.Domain.Enums;

namespace DataEntry.Audit.Application.DTOs
{
    public class AuditEntryDto
    {
        #region Chave Primária
        
        /// <summary>
        /// Identificador único do log de auditoria
        /// </summary>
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
        public string EntityName { get; set; } = string.Empty;
        
        /// <summary>
        /// ID da entidade que foi modificada
        /// </summary>
        public string? EntityId { get; set; }
        
        /// <summary>
        /// Nome da tabela que foi modificada
        /// </summary>
        public string TableName { get; set; } = string.Empty;
        
        #endregion

        #region Dados da Modificação
        
        /// <summary>
        /// Valores antigos (JSON) - para ações de Update e Delete
        /// </summary>
        public string? OldValues { get; set; }
        
        /// <summary>
        /// Valores novos (JSON) - para ações de Create e Update
        /// </summary>
        public string? NewValues { get; set; }
        
        /// <summary>
        /// Propriedades que foram modificadas (JSON array)
        /// </summary>
        public string? ChangedProperties { get; set; }
        
        #endregion

        #region Informações do Usuário
        
        /// <summary>
        /// ID do usuário que realizou a ação
        /// </summary>
        public string? UserId { get; set; }
        
        /// <summary>
        /// Nome do usuário que realizou a ação
        /// </summary>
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
        public string? AdditionalInfo { get; set; }
        
        #endregion
    }
}
