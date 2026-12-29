using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;
using System.Linq.Expressions;

namespace DataEntry.Opportunity.Application.Interfaces
{
    public interface IOpportunityService : IGenericApplicationService<OpportunityDto>
    {
        Task<IEnumerable<OpportunitySearchResultDto>> SearchMyOpportunities(string? email, string? documentNumber, string? clientName, string? opportunityId, string? engagement);
    }
}
