using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Interfaces.Services
{
    public interface ISystemProfilePermissionDomainService : IGenericDomainService<SystemProfilePermission>
    {
        
        Task<IEnumerable<SystemProfilePermission>> GetAllWithInfoAsync();
        Task<IEnumerable<SystemProfilePermission>> GetBySystemProfileIdWithInfoAsync(int id);
        ICollection<Permission> GetBySystemProfilesId(List<int> guids, string type);
    }
}


