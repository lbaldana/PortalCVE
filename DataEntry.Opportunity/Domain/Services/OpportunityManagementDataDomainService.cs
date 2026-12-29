//using DataEntry.Opportunity.Domain.Entities;
//using DataEntry.Opportunity.Domain.Interfaces.Repositories;
//using DataEntry.Opportunity.Domain.Interfaces.Services;
//using DataEntry.Shared.Common.Interfaces;
//using DataEntry.Shared.Common.Services;

//namespace DataEntry.Opportunity.Domain.Services
//{
//    public class OpportunityManagementDataDomainService(
//        IOpportunityManagementDataRepository opportunityManagementDataRepository, 
//        IUnitOfWork unitOfWork) : GenericDomainService<OpportunityManagementData>(opportunityManagementDataRepository, unitOfWork), IOpportunityManagementDataDomainService
//    {
//        private IOpportunityManagementDataRepository _opportunityManagementDataRepository = opportunityManagementDataRepository ?? throw new ArgumentNullException(nameof(opportunityManagementDataRepository));
//    }
//}
