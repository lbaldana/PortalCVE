using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Interfaces.Repositories
{
    public interface IClientManagementRepository : IRepository<ClientManagement>
    {
        Task<IEnumerable<ClientManagement>> GetByClientAsync(int clientId);
    }
}

