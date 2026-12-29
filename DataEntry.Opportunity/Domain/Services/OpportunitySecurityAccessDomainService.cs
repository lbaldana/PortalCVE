using DataEntry.Opportunity.Domain.Entities;
using DataEntry.Opportunity.Domain.Interfaces.Repositories;
using DataEntry.Opportunity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Opportunity.Domain.Services
{
    public class OpportunitySecurityAccessDomainService(
        IOpportunitySecurityAccessRepository OpportunitySecurityAccessRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<OpportunitySecurityAccess>(OpportunitySecurityAccessRepository, unitOfWork), IOpportunitySecurityAccessDomainService
    {
        private IOpportunitySecurityAccessRepository _OpportunitySecurityAccessRepository = OpportunitySecurityAccessRepository ?? throw new ArgumentNullException(nameof(OpportunitySecurityAccessRepository));
    }
}
