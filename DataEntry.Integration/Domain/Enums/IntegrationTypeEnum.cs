namespace DataEntry.Integration.Domain.Enums
{
    /// <summary>
    /// Enum para tipos de integração
    /// Baseado no HasData de IntegrationTypeConfiguration
    /// </summary>
    public enum IntegrationTypeEnum
    {
        /// <summary>
        /// DRM - Code: "DRM", Endpoint: "https://api.drm"
        /// </summary>
        DRM = 1,
        
        /// <summary>
        /// DCCS - Code: "DCCS", Endpoint: "https://api.dccs"
        /// </summary>
        DCCS = 2,
        
        /// <summary>
        /// DESC - Code: "DESC", Endpoint: "https://api.desc"
        /// </summary>
        DESC = 3,
        
        /// <summary>
        /// BCK - Code: "BCK", Endpoint: "https://api.bck"
        /// </summary>
        BCK = 4,
        
        /// <summary>
        /// RPA - Code: "RPA", Endpoint: "https://api.rpa"
        /// </summary>
        RPA = 5,
        
        /// <summary>
        /// CRM - Code: "CRM", Endpoint: "https://api.crm"
        /// </summary>
        CADASTRO = 6,


        SmartNet = 7
    }
}