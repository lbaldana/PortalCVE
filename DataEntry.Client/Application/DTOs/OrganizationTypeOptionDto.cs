namespace DataEntry.Client.Application.DTOs
{

    /// <summary>
    /// DTO para opções de dropdown de tipo de organização
    /// </summary>
    public class OrganizationTypeOptionDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Code { get; set; }
    }
}
