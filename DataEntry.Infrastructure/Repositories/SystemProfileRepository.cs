using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;

namespace DataEntry.Infrastructure.Repositories
{
    public class SystemProfileRepository : GenericRepository<SystemProfile>, ISystemProfileRepository
    {
        public SystemProfileRepository(DataEntryDbContext context) : base(context)
        {
        }

        // Aqui você pode adicionar métodos específicos para SystemProfile, se necessário
    }
}


