namespace DataEntry.Audit.Domain.Enums
{
    /// <summary>
    /// Enum para definir os tipos de ações de auditoria
    /// </summary>
    public enum AuditAction
    {
        /// <summary>
        /// Ação de criação de entidade
        /// </summary>
        Create,
        
        /// <summary>
        /// Ação de atualização de entidade
        /// </summary>
        Update,
        
        /// <summary>
        /// Ação de exclusão de entidade
        /// </summary>
        Delete,
        
        /// <summary>
        /// Ação desconhecida ou não mapeada
        /// </summary>
        Unknown
    }

    public static class AuditActionExtensions
    {
        public static string ToDescription(this AuditAction action)
        {
            return action switch
            {
                AuditAction.Create => "CREATE",
                AuditAction.Update => "UPDATE",
                AuditAction.Delete => "DELETE",
                AuditAction.Unknown => "UNKNOWN",
                _ => "Desconhecido"
            };
        }
    }
}