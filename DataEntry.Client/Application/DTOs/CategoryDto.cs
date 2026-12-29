namespace DataEntry.Client.Application.DTOs
{
    /// <summary>
    /// DTO para categoria
    /// </summary>
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Code { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? CategoryCode { get; set; }
        public int CategoryID { get; set; }
        public int? Priority { get; set; }
        public bool? RelationshipFlag { get; set; }
        public int? SortKey { get; set; }
    }
}
