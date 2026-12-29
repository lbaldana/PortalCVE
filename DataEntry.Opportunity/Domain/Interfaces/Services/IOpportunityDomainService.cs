using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Opportunity.Domain.Interfaces.Services
{
    public interface IOpportunityDomainService : IGenericDomainService<DataEntry.Opportunity.Domain.Entities.Opportunity>
    {
        Task<IEnumerable<OpportunitySearchResultDto>> SearchMyOpportunities(string? email, string? documentNumber, string? clientName, string? opportunityId, string? engagement);
    }
}
