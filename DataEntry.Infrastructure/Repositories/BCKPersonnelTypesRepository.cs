using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class BCKPersonnelTypesRepository(DataEntryDbContext context) : GenericRepository<BCKPersonnelTypes>(context), IBCKPersonnelTypesRepository
    {
        public async Task<IEnumerable<BCKPersonnelTypes>> GetActiveAsync()
        {
            return await _context.Set<BCKPersonnelTypes>()
                .Where(bpt => bpt.IsActive)
                .ToListAsync();
        }
    }
}
