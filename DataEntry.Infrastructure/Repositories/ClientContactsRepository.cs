using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class ClientContactsRepository(DataEntryDbContext context) : GenericRepository<ClientContacts>(context), IClientContactsRepository
    {
        public async Task<IEnumerable<ClientContacts>> GetActiveAsync()
        {
            return await _context.Set<ClientContacts>()
                .Where(cc => cc.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<ClientContacts>> GetByClientAsync(int clientId)
        {
            return await _context.Set<ClientContacts>()
                .Where(cc => cc.ClientID == clientId)
                .ToListAsync();
        }

        public async Task<ClientContacts?> GetByClientAndValueAndTypeAsync(int clientId, string contactValue, int contactTypeId)
        {
            return await _context.Set<ClientContacts>()
                .FirstOrDefaultAsync(cc => cc.ClientID == clientId &&
                                         cc.ContactValue == contactValue &&
                                         cc.ContactsTypeID == contactTypeId);
        }

        public async Task<IEnumerable<ClientContacts>> GetByContactTypeAsync(int contactTypeId)
        {
            return await _context.Set<ClientContacts>()
                .Where(cc => cc.ContactsTypeID == contactTypeId && cc.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<ClientContacts>> GetActiveByClientAsync(int clientId)
        {
            return await _context.Set<ClientContacts>()
                .Where(cc => cc.ClientID == clientId && cc.IsActive)
                .ToListAsync();
        }
    }
}
