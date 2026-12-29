using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Application.Services
{
    public class PrivacyPolicyService : GenericApplicationService<PrivacyPolicy, PrivacyPolicyDto, IPrivacyPolicyDomainService>, IPrivacyPolicyService
    {

        protected readonly ISystemProfilePermissionDomainService _systemProfilePermissionDomainService;

        public PrivacyPolicyService(
        IPrivacyPolicyDomainService PrivacyPolicyDomainService,
        IMapper mapper, ISystemProfilePermissionDomainService systemProfilePermissionDomainService) : base(PrivacyPolicyDomainService, mapper)
        {
            _systemProfilePermissionDomainService = systemProfilePermissionDomainService;
        }

        public async Task<IEnumerable<PrivacyPolicyDto>> GetAllWithInfoAsync()
        {
            var entities = await _domainService.GetAllWithInfoAsync();
            return _mapper.Map<IEnumerable<PrivacyPolicyDto>>(entities);
        }

        public async Task<PrivacyPolicyDto> GetLastAsync()
        {
            var entities = await _domainService.GetLastAsync();
            return _mapper.Map<PrivacyPolicyDto>(entities);
        }


    }
}


