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
    public class UserPrivacyPolicyAcceptService(
        IUserPrivacyPolicyAcceptDomainService UserPrivacyPolicyAcceptDomainService,
        IMapper mapper) : GenericApplicationService<UserPrivacyPolicyAccept, UserPrivacyPolicyAcceptDto, IUserPrivacyPolicyAcceptDomainService>(UserPrivacyPolicyAcceptDomainService, mapper), IUserPrivacyPolicyAcceptService
    {
        public async Task<IEnumerable<UserPrivacyPolicyAcceptDto>> GetAllWithInfoAsync()
        {
            var entities = await _domainService.GetAllWithInfoAsync();
            return _mapper.Map<IEnumerable<UserPrivacyPolicyAcceptDto>>(entities);
        }


        public async Task<bool> HasAcceptedLastPrivacyPolicy(int UserId)
        {
            return await _domainService.HasAcceptedLastPrivacyPolicy(UserId);
        }

    }
}



