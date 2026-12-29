namespace DataEntry.Client.Domain.ValueObjects
{
    /// <summary>
    /// Value Object para representar informações de tipos de contato
    /// Evita dependência direta com o contexto Identity
    /// </summary>
    public class ContactTypeInfo
    {
        public int ContactsTypeID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }
}
