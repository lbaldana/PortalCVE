using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Opportunity.Domain.Interfaces.Repositories
{
    public interface IOpportunityDashboardRepository : IRepository<DataEntry.Opportunity.Domain.Entities.OpportunityDashboard>
    {
        Task<IEnumerable<OpportunityDashboard>> MyDashboard(string? email, string? manager, string? opportunityId);

        Task<bool> SaveSRMid(long idOppDashboardIX, string srmId);

        Task<IEnumerable<string>> GetAllManagersAsync();
    }
}
