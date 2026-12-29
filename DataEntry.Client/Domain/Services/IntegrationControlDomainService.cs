using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Integration.Domain.Entities;
using DataEntry.Integration.Domain.Interfaces.Repositories;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Client.Domain.Services
{
    public class IntegrationControlDomainService(
       IIntegrationControlRepository IntegrationControlRepository,
       IUnitOfWork unitOfWork) : GenericDomainService<IntegrationControl>(IntegrationControlRepository, unitOfWork), IIntegrationControlDomainService
    {
        private IIntegrationControlRepository _IntegrationControlRepository = IntegrationControlRepository ?? throw new ArgumentNullException(nameof(IntegrationControlRepository));



    }
}

