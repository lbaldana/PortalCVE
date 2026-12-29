namespace DataEntry.Integration.Domain.Enums
{
    /// <summary>
    /// Enum para tipos de entidade que podem ter integração
    /// Baseado no HasData de IntegrationEntityTypeConfiguration
    /// </summary>
    public enum IntegrationEntityTypeEnum
    {
        /// <summary>
        /// Cliente - Code: "CLIENT", TableName: "Client"
        /// </summary>
        Client = 1,
        
        /// <summary>
        /// Oportunidade - Code: "OPPORTUNITY", TableName: "Opportunity"
        /// </summary>
        Opportunity = 2,
        
        /// <summary>
        /// Background Check - Code: "BCK", TableName: "BackgroundCheck"
        /// </summary>
        BackgroundCheck = 4
    }
}