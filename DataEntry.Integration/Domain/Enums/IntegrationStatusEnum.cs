namespace DataEntry.Integration.Domain.Enums
{
    /// <summary>
    /// Enum para status de integração
    /// Baseado no HasData de IntegrationStatusConfiguration
    /// </summary>
    public enum IntegrationStatusEnum
    {
        /// <summary>
        /// Aceito - Code: "ACCEPTED"
        /// </summary>
        Accepted = 1,
        
        /// <summary>
        /// Conflito - Code: "CONFLICT"
        /// </summary>
        Conflict = 2,
        
        /// <summary>
        /// Rejeitado - Code: "REJECTED"
        /// </summary>
        Rejected = 3,
        
        /// <summary>
        /// Pendente - Code: "PENDING"
        /// </summary>
        Pending = 4,
        
        /// <summary>
        /// Em revisão - Code: "UNDER_REVIEW"
        /// </summary>
        UnderReview = 5,
        
        /// <summary>
        /// Falha - Code: "FAILED"
        /// </summary>
        Failed = 6,
        
        /// <summary>
        /// Cancelado - Code: "CANCELLED"
        /// </summary>
        Cancelled = 7
    }
}