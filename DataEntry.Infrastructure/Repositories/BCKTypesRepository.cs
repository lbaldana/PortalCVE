using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class BCKTypesRepository(DataEntryDbContext context) : GenericRepository<BCKTypes>(context), IBCKTypesRepository
    {
        public async Task<IEnumerable<BCKTypes>> GetActiveAsync()
        {
            return await _context.Set<BCKTypes>()
                .Where(bt => bt.IsActive)
                .ToListAsync();
        }

        public async Task<BCKTypes?> GetByCodeAsync(string code)
        {
            return await _context.Set<BCKTypes>()
                .FirstOrDefaultAsync(bt => bt.Code == code && bt.IsActive);
        }

        public async Task<BCKTypes?> GetByNameAsync(string name)
        {
            return await _context.Set<BCKTypes>()
                .FirstOrDefaultAsync(bt => bt.Name == name && bt.IsActive);
        }
    }
}
