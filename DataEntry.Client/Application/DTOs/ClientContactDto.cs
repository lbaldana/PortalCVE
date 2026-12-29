namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para contatos do cliente
    /// </summary>
    public class ClientContactDto
    {
        public int ClientContactID { get; set; }
        public int ClientID { get; set; }
        public int ContactsTypeID { get; set; }
        public string ContactValue { get; set; } = string.Empty;
        public string? Description { get; set; }

        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        
        // Dados do tipo de contato
        public string ContactTypeName { get; set; } = string.Empty;
        public string ContactTypeCode { get; set; } = string.Empty;
    }
}
