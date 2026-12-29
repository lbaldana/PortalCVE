//using DataEntry.Opportunity.Domain.Entities;
//using DataEntry.Opportunity.Domain.Interfaces.Repositories;
//using DataEntry.Opportunity.Domain.Interfaces.Services;
//using DataEntry.Shared.Common.Interfaces;
//using DataEntry.Shared.Common.Services;

//namespace DataEntry.Opportunity.Domain.Services
//{
//    public class OpportunityDetailsDomainService(
//        IOpportunityDetailsRepository opportunityDetailsRepository, 
//        IUnitOfWork unitOfWork) : GenericDomainService<OpportunityDetails>(opportunityDetailsRepository, unitOfWork), IOpportunityDetailsDomainService
//    {
//        private IOpportunityDetailsRepository _opportunityDetailsRepository = opportunityDetailsRepository ?? throw new ArgumentNullException(nameof(opportunityDetailsRepository));
//    }
//}
