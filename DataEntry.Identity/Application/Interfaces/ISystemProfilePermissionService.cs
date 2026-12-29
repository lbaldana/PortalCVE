using DataEntry.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Application.Interfaces
{
    public interface ISystemProfilePermissionService : IGenericApplicationService<SystemProfilePermissionDto>
    {
        Task<IEnumerable<SystemProfilePermissionDto>> GetAllWithInfoAsync();
        Task<IEnumerable<SystemProfilePermissionDto>> GetBySystemProfileIdWithInfoAsync(int id);
    }
}


