using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Opportunity.Domain.Interfaces.Repositories;
using DataEntry.Opportunity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Opportunity.Domain.Services
{
    public class OpportunityDashboardDomainService(
        IOpportunityDashboardRepository opportunityDashboardRepository, 
        IUnitOfWork unitOfWork) : GenericDomainService<DataEntry.Opportunity.Domain.Entities.OpportunityDashboard>(opportunityDashboardRepository, unitOfWork), IOpportunityDashboardDomainService
    {
        private IOpportunityDashboardRepository _opportunityDashboardRepository = opportunityDashboardRepository ?? throw new ArgumentNullException(nameof(opportunityDashboardRepository));

        public async Task<IEnumerable<OpportunityDashboard>> MyDashboard(string? email, string? manager, string? opportunityId)
        {
            return await _opportunityDashboardRepository.MyDashboard(email, manager, opportunityId);
        }

        public async Task<bool> SaveSRMid(long idOppDashboardIX, string srmId)
        {
            return await _opportunityDashboardRepository.SaveSRMid(idOppDashboardIX, srmId);
        }
        public async Task<IEnumerable<string>> GetAllManagersAsync()
        {
            return await _opportunityDashboardRepository.GetAllManagersAsync();
        }
    }
}
