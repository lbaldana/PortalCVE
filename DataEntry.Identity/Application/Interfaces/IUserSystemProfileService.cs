using DataEntry.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Application.Interfaces
{
    public interface IUserSystemProfileService : IGenericApplicationService<UserSystemProfileDto>
    {
        Task<IEnumerable<UserSystemProfileDto>> GetAllBySystemProfileWithInfoAsync(string profileName);
        Task<IEnumerable<UserSystemProfileDto>> GetAllWithInfoAsync();
        ICollection<PermissionDto> GetPermissionListByUser(int id, string type);
        Task<IEnumerable<UserSystemProfileDto>> GetAllByUserWithInfoAsync(int userId);
        ICollection<PermissionDto> GetPermissionListByUser(int userId, string type, int profileId);
    }
}


