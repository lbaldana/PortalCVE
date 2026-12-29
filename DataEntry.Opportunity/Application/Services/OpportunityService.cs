using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Opportunity.Application.Interfaces;
using DataEntry.Opportunity.Domain.Entities;
using AutoMapper;
using DataEntry.Opportunity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Opportunity.Application.Services
{
    public class OpportunityService(
        IOpportunityDomainService opportunityDomainService,
        IMapper mapper) : GenericApplicationService<DataEntry.Opportunity.Domain.Entities.Opportunity, OpportunityDto, IOpportunityDomainService>(opportunityDomainService, mapper), IOpportunityService
    {
        public async Task<IEnumerable<OpportunitySearchResultDto>> SearchMyOpportunities(string? email, string? documentNumber, string? clientName, string? opportunityId, string? engagement)
        {
            var list = await _domainService.SearchMyOpportunities(email, documentNumber, clientName, opportunityId, engagement);
            return list;//_mapper.Map<IEnumerable<OpportunityDto>>(list);
        }
    }
}
