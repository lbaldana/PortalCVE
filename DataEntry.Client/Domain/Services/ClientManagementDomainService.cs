using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Domain.Services
{
    public class ClientManagementDomainService(
        IClientManagementRepository ClientManagementRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<ClientManagement>(ClientManagementRepository, unitOfWork), IClientManagementDomainService
    {
        private IClientManagementRepository _ClientManagementRepository = ClientManagementRepository ?? throw new ArgumentNullException(nameof(ClientManagementRepository));
    


      public async Task<IEnumerable<ClientManagement>> GetByClientAsync(int clientId)
        {
            // Buscar pessoas responsáveis pelo cliente
            return await _ClientManagementRepository.GetByClientAsync(clientId);
        }
    }
}

