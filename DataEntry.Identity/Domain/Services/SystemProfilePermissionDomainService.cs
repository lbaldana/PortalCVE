using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Domain.Services
{
    public class SystemProfilePermissionDomainService(
        ISystemProfilePermissionRepository SystemProfilePermissionRepository, 
        IUnitOfWork unitOfWork) : GenericDomainService<SystemProfilePermission>(SystemProfilePermissionRepository, unitOfWork), ISystemProfilePermissionDomainService
    {
        private ISystemProfilePermissionRepository _SystemProfilePermissionRepository = SystemProfilePermissionRepository ?? throw new ArgumentNullException(nameof(SystemProfilePermissionRepository));

        public Task<IEnumerable<SystemProfilePermission>> GetAllWithInfoAsync()
        {
            return _SystemProfilePermissionRepository.GetAllWithInfoAsync();
        }

        public Task<IEnumerable<SystemProfilePermission>> GetBySystemProfileIdWithInfoAsync(int id)
        {
            return _SystemProfilePermissionRepository.GetBySystemProfileIdWithInfoAsync(id);
        }

        public ICollection<Permission> GetBySystemProfilesId(List<int> guids, string type)
        {
            return _SystemProfilePermissionRepository.GetBySystemProfilesId(guids,type);
        }
    }
}


