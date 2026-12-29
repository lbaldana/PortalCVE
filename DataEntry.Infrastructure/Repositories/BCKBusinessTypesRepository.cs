using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace DataEntry.Infrastructure.Repositories
{
    public class BCKBusinessTypesRepository(DataEntryDbContext context) : GenericRepository<BCKBusinessTypes>(context), IBCKBusinessTypesRepository
    {
        public async Task<IEnumerable<BCKBusinessTypes>> GetAsync()
        {
            return await _context.Set<BCKBusinessTypes>()
                .ToListAsync();
        }

        public async Task<BCKBusinessTypes?> GetByCodeAsync(int code)
        {
            return await _context.Set<BCKBusinessTypes>()
                .FirstOrDefaultAsync(bt => bt.Code == code);
        }

        public async Task<BCKBusinessTypes?> GetByBusinessAsync(string business)
        {
            return await _context.Set<BCKBusinessTypes>()
                .FirstOrDefaultAsync(bt => bt.Business == business);
        }
    }
}