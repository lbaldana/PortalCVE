

namespace DataEntry.Identity.Application.DTOs.Login
{
    public class LoginResponseDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Token { get; set; }
        public DateTime? ExpirationDate { get; set; }
        //public UserInfoDto? User { get; set; }
    }
}
