using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class ClientResponsiblePersonnelContactsRepository(DataEntryDbContext context) : GenericRepository<ClientResponsiblePersonnelContacts>(context), IClientResponsiblePersonnelContactsRepository
    {
        public async Task<IEnumerable<ClientResponsiblePersonnelContacts>> GetActiveAsync()
        {
            return await _context.Set<ClientResponsiblePersonnelContacts>()
                .Where(crpc => crpc.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<ClientResponsiblePersonnelContacts>> GetByResponsiblePersonnelAsync(int responsiblePersonnelId)
        {
            return await _context.Set<ClientResponsiblePersonnelContacts>()
                .Where(crpc => crpc.ClientResponsiblePersonnelID == responsiblePersonnelId)
                .ToListAsync();
        }

        public async Task<ClientResponsiblePersonnelContacts?> GetByResponsiblePersonnelAndValueAndTypeAsync(int responsiblePersonnelId, string contactValue, int contactTypeId)
        {
            return await _context.Set<ClientResponsiblePersonnelContacts>()
                .FirstOrDefaultAsync(crpc => crpc.ClientResponsiblePersonnelID == responsiblePersonnelId &&
                                           crpc.ContactValue == contactValue &&
                                           crpc.ContactsTypeID == contactTypeId);
        }

        public async Task<IEnumerable<ClientResponsiblePersonnelContacts>> GetByContactTypeAsync(int contactTypeId)
        {
            return await _context.Set<ClientResponsiblePersonnelContacts>()
                .Where(crpc => crpc.ContactsTypeID == contactTypeId && crpc.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<ClientResponsiblePersonnelContacts>> GetActiveByResponsiblePersonnelAsync(int responsiblePersonnelId)
        {
            return await _context.Set<ClientResponsiblePersonnelContacts>()
                .Where(crpc => crpc.ClientResponsiblePersonnelID == responsiblePersonnelId && crpc.IsActive)
                .ToListAsync();
        }
    }
}
