namespace DataEntry.Client.Domain.ValueObjects
{
    /// <summary>
    /// Value Object para representar informações do usuário
    /// Evita dependência direta com o contexto Identity
    /// </summary>
    public class UserInfo
    {
        public int UserID { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string UserFunction { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
