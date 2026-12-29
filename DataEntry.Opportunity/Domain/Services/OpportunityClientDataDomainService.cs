//using DataEntry.Opportunity.Domain.Entities;
//using DataEntry.Opportunity.Domain.Interfaces.Repositories;
//using DataEntry.Opportunity.Domain.Interfaces.Services;
//using DataEntry.Shared.Common.Interfaces;
//using DataEntry.Shared.Common.Services;

//namespace DataEntry.Opportunity.Domain.Services
//{
//    public class OpportunityClientDataDomainService(
//        IOpportunityClientDataRepository opportunityClientDataRepository, 
//        IUnitOfWork unitOfWork) : GenericDomainService<OpportunityClientData>(opportunityClientDataRepository, unitOfWork), IOpportunityClientDataDomainService
//    {
//        private IOpportunityClientDataRepository _opportunityClientDataRepository = opportunityClientDataRepository ?? throw new ArgumentNullException(nameof(opportunityClientDataRepository));
//    }
//}
