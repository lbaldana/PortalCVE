using DataEntry.Identity.Application.DTOs.Login;
using DataEntry.Identity.Application.DTOs.User;

namespace DataEntry.Identity.Application.Interfaces
{
    public interface IUserAuthenticationService
    {
        //Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequest);
        Task<bool> ValidateTokenAsync(string token);
        Task LogoutAsync(string token);
        Task<UserInfoDto?> GetUserFromTokenAsync(string token);
    }
}
