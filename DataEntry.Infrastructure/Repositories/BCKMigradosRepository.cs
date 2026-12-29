using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class BCKMigradosRepository(DataEntryDbContext context) : GenericRepository<BCKMigrados>(context), IBCKMigradosRepository
    {
        public async Task<IEnumerable<BCKMigrados>> GetByDocumentNumberAsync(string documentNumber)
        {
            return await _context.Set<BCKMigrados>()
                .Where(bp => bp.DocumentNumber == documentNumber)
                .ToListAsync();
        }
    }
}
