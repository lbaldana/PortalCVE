using DataEntry.Client.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class ClientManagementRepository : GenericRepository<ClientManagement>, IClientManagementRepository
    {
        public ClientManagementRepository(DataEntryDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ClientManagement>> GetByClientAsync(int clientId)
        {
            return await _dbSet.Where(w => w.ClientId == clientId).ToListAsync();
        }
    }
}



