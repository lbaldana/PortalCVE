using Microsoft.EntityFrameworkCore;
using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;

namespace DataEntry.Infrastructure.Repositories
{
    public class ContactsTypeRepository(DataEntryDbContext context) : GenericRepository<ContactsType>(context), IContactsTypeRepository
    {
        public async Task<IEnumerable<ContactsType>> GetActiveContactsTypesAsync()
        {
            return await _context.Set<ContactsType>()
                .Where(ct => ct.IsActive)
                .OrderBy(ct => ct.Name)
                .ToListAsync();
        }

        public async Task<ContactsType?> GetByCodeAsync(string code)
        {
            return await _context.Set<ContactsType>()
                .FirstOrDefaultAsync(ct => ct.Code == code && ct.IsActive);
        }
    }
}
