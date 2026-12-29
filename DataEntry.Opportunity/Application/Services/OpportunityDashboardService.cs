using AutoMapper;
using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Opportunity.Application.Interfaces;
using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Opportunity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Opportunity.Application.Services
{
    public class OpportunityDashboardService(
        IOpportunityDashboardDomainService opportunityDashboardDomainService,
        IMapper mapper) : GenericApplicationService<DataEntry.Opportunity.Domain.Entities.OpportunityDashboard, OpportunityDashboardDto, IOpportunityDashboardDomainService>(opportunityDashboardDomainService, mapper), IOpportunityDashboardService
    {
        public async Task<IEnumerable<OpportunityDashboardDto>> MyDashboard(string? email, string? manager, string? opportunityId)
        {
            var list = await _domainService.MyDashboard(email, manager, opportunityId);
            return _mapper.Map<IEnumerable<OpportunityDashboardDto>>(list);
        }

        public Task<bool> SaveSRMid(long idOppDashboardIX, string srmId)
        {
            return _domainService.SaveSRMid(idOppDashboardIX, srmId);
        }

        public async Task<IEnumerable<ManagerDto>> GetAllManagersAsync()
        {
            var managers = await _domainService.GetAllManagersAsync();

            return managers.Select(x => new ManagerDto
            {
                Name = x
            });
        }
    }
}
