namespace DataEntry.Audit.Application.DTOs
{
    /// <summary>
    /// DTO para representar informações do status de integração
    /// </summary>
    public class IntegrationStatusDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
    }
}