using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Opportunity.Domain.Interfaces.Repositories;

namespace DataEntry.Infrastructure.Repositories
{
    public class OpportunitySecurityAccessRepository : GenericRepository<OpportunitySecurityAccess>, IOpportunitySecurityAccessRepository
    {
        public OpportunitySecurityAccessRepository(DataEntryDbContext context) : base(context)
        {
        }

        // Aqui você pode adicionar métodos específicos para OpportunitySecurityAccess, se necessário
    }
}
