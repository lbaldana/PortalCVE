using DataEntry.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Application.Interfaces
{
    public interface IUserService : IGenericApplicationService<UserDto>
    {
        UserDto GetByEmail(string email);
        
        /// <summary>
        /// Obtém todos os usuários ativos (isActive = true)
        /// </summary>
        Task<IEnumerable<UserDto>> GetActiveUsersAsync();
        UserDto Authenticate(string user, string pass);

        Task<IEnumerable<UserDto>> GetAllByProfileAsync(int systemProfileID);
    }
}


