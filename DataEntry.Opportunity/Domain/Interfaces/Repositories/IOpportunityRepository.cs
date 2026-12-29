using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Opportunity.Domain.Interfaces.Repositories
{
    public interface IOpportunityRepository : IRepository<DataEntry.Opportunity.Domain.Entities.Opportunity>
    {
        Task<IEnumerable<OpportunitySearchResultDto>> SearchMyOpportunities(string? email, string? documentNumber, string? clientName, string? opportunityId, string? engagement);
    }
}
