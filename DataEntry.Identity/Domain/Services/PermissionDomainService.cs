using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Domain.Services
{
    public class PermissionDomainService(
        IPermissionRepository PermissionRepository, 
        IUnitOfWork unitOfWork) : GenericDomainService<Permission>(PermissionRepository, unitOfWork), IPermissionDomainService
    {
        private IPermissionRepository _PermissionRepository = PermissionRepository ?? throw new ArgumentNullException(nameof(PermissionRepository));
    }
}

