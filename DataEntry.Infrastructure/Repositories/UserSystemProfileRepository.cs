using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class UserSystemProfileRepository : GenericRepository<UserSystemProfile>, IUserSystemProfileRepository
    {
        public UserSystemProfileRepository(DataEntryDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<UserSystemProfile>> GetAllBySystemProfileWithInfoAsync(string profileName)
        {
            return await _dbSet
              .Include(spp => spp.SystemProfile)
              .Include(spp => spp.User).Where(w => w.SystemProfile.Name.ToLower() == profileName.ToLower()).ToListAsync();
        }

        public async Task<IEnumerable<UserSystemProfile>> GetAllByUserWithInfoAsync(int userId)
        {
            return await _dbSet
           .Include(spp => spp.SystemProfile)
           .Include(spp => spp.User).Where(w => w.UserId == userId).ToListAsync();
        }

        public async Task<IEnumerable<UserSystemProfile>> GetAllWithInfoAsync()
        {
            return await _dbSet
                .Include(spp => spp.SystemProfile)
                .Include(spp => spp.User)
                .ToListAsync();
        }
        public ICollection<UserSystemProfile> GetByUserId(int id)
        {
             return _dbSet.Where(w => w.UserId == id).ToList();
        }

        // Aqui você pode adicionar métodos específicos para UserSystemProfile, se necessário
    }
}


