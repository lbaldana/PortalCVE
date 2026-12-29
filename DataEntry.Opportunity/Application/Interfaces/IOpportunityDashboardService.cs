using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;
using System.Linq.Expressions;

namespace DataEntry.Opportunity.Application.Interfaces
{
    public interface IOpportunityDashboardService : IGenericApplicationService<OpportunityDashboardDto>
    {
        Task<IEnumerable<OpportunityDashboardDto>> MyDashboard(string? email, string? manager, string? opportunityId);

        Task<bool> SaveSRMid(long idOppDashboardIX, string srmId);

        Task<IEnumerable<ManagerDto>> GetAllManagersAsync();
    }
}
