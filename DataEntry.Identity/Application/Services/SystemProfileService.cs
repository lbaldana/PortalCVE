using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Application.Services
{
    public class SystemProfileService(
        ISystemProfileDomainService  SystemProfileDomainService, 
        IMapper mapper) : GenericApplicationService<SystemProfile, SystemProfileDto, ISystemProfileDomainService>(SystemProfileDomainService, mapper), ISystemProfileService
    {
    }
}


