using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Client.Application.Services
{
    public class ClientManagementService(
        IClientManagementDomainService  ClientManagementDomainService, 
        IMapper mapper) : GenericApplicationService<ClientManagement, ClientManagementDto, IClientManagementDomainService>(ClientManagementDomainService, mapper), IClientManagementService
    {
    }
}

