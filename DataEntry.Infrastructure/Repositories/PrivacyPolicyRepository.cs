using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class PrivacyPolicyRepository : GenericRepository<PrivacyPolicy>, IPrivacyPolicyRepository
    {
        public PrivacyPolicyRepository(DataEntryDbContext context) : base(context)
        {
        }

        public async Task<PrivacyPolicy?> GetLastAsync()
        {

            return await _dbSet
                .Where(w => w.Active == true)
                .OrderByDescending(o => o.CreatedDate)
                .ThenByDescending(o => o.Id) // Garante ordenação determinística
                .FirstOrDefaultAsync();

        }


        public async Task<IEnumerable<PrivacyPolicy>> GetAllWithInfoAsync()
        {
            return await _dbSet
                .Include(spp => spp.User)
                .ToListAsync();
        }

       
    }
}


