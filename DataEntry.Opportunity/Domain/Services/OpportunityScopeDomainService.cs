//using DataEntry.Opportunity.Domain.Entities;
//using DataEntry.Opportunity.Domain.Interfaces.Repositories;
//using DataEntry.Opportunity.Domain.Interfaces.Services;
//using DataEntry.Shared.Common.Interfaces;
//using DataEntry.Shared.Common.Services;

//namespace DataEntry.Opportunity.Domain.Services
//{
//    public class OpportunityScopeDomainService(
//        IOpportunityScopeRepository opportunityScopeRepository, 
//        IUnitOfWork unitOfWork) : GenericDomainService<OpportunityScope>(opportunityScopeRepository, unitOfWork), IOpportunityScopeDomainService
//    {
//        private IOpportunityScopeRepository _opportunityScopeRepository = opportunityScopeRepository ?? throw new ArgumentNullException(nameof(opportunityScopeRepository));
//    }
//}
