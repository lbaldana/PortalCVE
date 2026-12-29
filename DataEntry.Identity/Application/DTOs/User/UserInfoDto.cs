namespace DataEntry.Identity.Application.DTOs.User
{
    public class UserInfoDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Role { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }
}