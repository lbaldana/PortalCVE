//using DataEntry.Opportunity.Domain.Entities;
//using DataEntry.Opportunity.Domain.Interfaces.Repositories;
//using DataEntry.Opportunity.Domain.Interfaces.Services;
//using DataEntry.Shared.Common.Interfaces;
//using DataEntry.Shared.Common.Services;

//namespace DataEntry.Opportunity.Domain.Services
//{
//    public class OpportunityHoursForecastDomainService(
//        IOpportunityHoursForecastRepository opportunityHoursForecastRepository, 
//        IUnitOfWork unitOfWork) : GenericDomainService<OpportunityHoursForecast>(opportunityHoursForecastRepository, unitOfWork), IOpportunityHoursForecastDomainService
//    {
//        private IOpportunityHoursForecastRepository _opportunityHoursForecastRepository = opportunityHoursForecastRepository ?? throw new ArgumentNullException(nameof(opportunityHoursForecastRepository));
//    }
//}
