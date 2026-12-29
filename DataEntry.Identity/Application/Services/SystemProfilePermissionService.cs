using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Identity.Domain.ValueObjects;
using DataEntry.Shared.Common.Services;
using System.Collections.Generic;

namespace DataEntry.Identity.Application.Services
{
    public class SystemProfilePermissionService(
        ISystemProfilePermissionDomainService SystemProfilePermissionDomainService,
        IMapper mapper) : GenericApplicationService<SystemProfilePermission, SystemProfilePermissionDto, ISystemProfilePermissionDomainService>(SystemProfilePermissionDomainService, mapper), ISystemProfilePermissionService
    {
        public async Task<IEnumerable<SystemProfilePermissionDto>> GetAllWithInfoAsync()
        {
            var entities = await _domainService.GetAllWithInfoAsync();
            return _mapper.Map<IEnumerable<SystemProfilePermissionDto>>(entities);
        }

        public async Task<IEnumerable<SystemProfilePermissionDto>> GetBySystemProfileIdWithInfoAsync(int id)
        {
            var entities = await _domainService.GetBySystemProfileIdWithInfoAsync(id);
            return _mapper.Map<IEnumerable<SystemProfilePermissionDto>>(entities);
        }
    }
}


