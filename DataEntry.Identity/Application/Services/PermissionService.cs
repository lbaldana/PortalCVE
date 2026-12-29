using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Application.Services
{
    public class PermissionService(
        IPermissionDomainService  PermissionDomainService, 
        IMapper mapper) : GenericApplicationService<Permission, PermissionDto, IPermissionDomainService>(PermissionDomainService, mapper), IPermissionService
    {
    }
}

