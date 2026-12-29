using DataEntry.Opportunity.Application.DTOs;
using DataEntry.Opportunity.Application.Interfaces;
using DataEntry.Opportunity.Domain.Entities;
using AutoMapper;
using DataEntry.Opportunity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Opportunity.Application.Services
{
    public class OpportunitySecurityAccessService(
        IOpportunitySecurityAccessDomainService OpportunitySecurityAccessDomainService,
        IMapper mapper) : GenericApplicationService<OpportunitySecurityAccess, OpportunitySecurityAccessDto, IOpportunitySecurityAccessDomainService>(OpportunitySecurityAccessDomainService, mapper), IOpportunitySecurityAccessService
    {
    }
}
