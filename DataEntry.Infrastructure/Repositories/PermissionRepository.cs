using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;

namespace DataEntry.Infrastructure.Repositories
{
    public class PermissionRepository : GenericRepository<Permission>, IPermissionRepository
    {
        public PermissionRepository(DataEntryDbContext context) : base(context)
        {
        }

        // Aqui você pode adicionar métodos específicos para Permission, se necessário
    }
}

