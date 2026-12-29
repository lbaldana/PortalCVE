namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para opções de tipos de BCK para dropdown
    /// </summary>
    public class BCKTypeOptionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
