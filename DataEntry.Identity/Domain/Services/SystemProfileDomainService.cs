using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Domain.Services
{
    public class SystemProfileDomainService(
        ISystemProfileRepository SystemProfileRepository, 
        IUnitOfWork unitOfWork) : GenericDomainService<SystemProfile>(SystemProfileRepository, unitOfWork), ISystemProfileDomainService
    {
        private ISystemProfileRepository _SystemProfileRepository = SystemProfileRepository ?? throw new ArgumentNullException(nameof(SystemProfileRepository));

    }
}


