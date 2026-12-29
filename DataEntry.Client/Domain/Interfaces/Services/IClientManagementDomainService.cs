using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    public interface IClientManagementDomainService : IGenericDomainService<ClientManagement>
    {
        Task<IEnumerable<ClientManagement>> GetByClientAsync(int clientId);
    }
}
