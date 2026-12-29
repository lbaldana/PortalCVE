namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para informações sobre quem modificou o cliente
    /// </summary>
    public class ClientChangeInfoDto
    {
        /// <summary>
        /// ID do usuário que fez a modificação
        /// </summary>
        public int? ChangedByUserID { get; set; }
        
        /// <summary>
        /// Nome completo do usuário que fez a modificação
        /// </summary>
        public string? ChangedByUserName { get; set; }
        
        /// <summary>
        /// Email do usuário que fez a modificação
        /// </summary>
        public string? ChangedByUserEmail { get; set; }
        
        /// <summary>
        /// Data da última modificação
        /// </summary>
        public DateTime? LastModifiedDate { get; set; }
    }
}
