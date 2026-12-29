namespace DataEntry.Application.DTOs
{
    public class PermissionDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;

        public string Key { get; set; } = string.Empty;
        public String Url { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;


    }
}

