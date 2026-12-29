using AutoMapper;
using DataEntry.Audit.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Integration.Domain.Entities;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Client.Application.Services
{
    public class IntegrationControlService : GenericApplicationService<IntegrationControl, IntegrationControlDto, IIntegrationControlDomainService>, IIntegrationControlService
    {
        public IntegrationControlService(IIntegrationControlDomainService domainService, IMapper mapper) : base(domainService, mapper)
        {
        }
    }
}