namespace DataEntry.Integration.Domain.Enums
{
    /// <summary>
    /// Enum para eventos de integração
    /// Baseado no HasData de IntegrationEventConfiguration
    /// </summary>
    public enum IntegrationEventEnum
    {
        /// <summary>
        /// Cadastro - Code: "CREATE"
        /// </summary>
        Create = 1,
        
        /// <summary>
        /// Atualização - Code: "UPDATE"
        /// </summary>
        Update = 2,
        
        /// <summary>
        /// Exclusão - Code: "DELETE"
        /// </summary>
        Delete = 3,
        
        /// <summary>
        /// Validação - Code: "VALIDATE"
        /// </summary>
        Validate = 4
    }
}