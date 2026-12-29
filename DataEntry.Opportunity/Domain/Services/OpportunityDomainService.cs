using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Opportunity.Domain.Interfaces.Repositories;
using DataEntry.Opportunity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Opportunity.Domain.Services
{
    public class OpportunityDomainService(
        IOpportunityRepository opportunityRepository, 
        IUnitOfWork unitOfWork) : GenericDomainService<DataEntry.Opportunity.Domain.Entities.Opportunity>(opportunityRepository, unitOfWork), IOpportunityDomainService
    {
        private IOpportunityRepository _opportunityRepository = opportunityRepository ?? throw new ArgumentNullException(nameof(opportunityRepository));

        public async Task<IEnumerable<OpportunitySearchResultDto>> SearchMyOpportunities(string? email, string? documentNumber, string? clientName, string? opportunityId, string? engagement)
        {
            return await _opportunityRepository.SearchMyOpportunities(email, documentNumber, clientName, opportunityId, engagement);
        }
    }
}
