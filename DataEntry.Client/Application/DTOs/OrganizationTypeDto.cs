namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para tipo de organização
    /// </summary>
    public class OrganizationTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Code { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
