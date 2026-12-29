using AutoMapper;
using DataEntry.Application.DTOs;
using DataEntry.Identity.Application.Interfaces;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Application.Services
{
    public class UserSystemProfileService : GenericApplicationService<UserSystemProfile, UserSystemProfileDto, IUserSystemProfileDomainService>, IUserSystemProfileService
    {

        protected readonly ISystemProfilePermissionDomainService _systemProfilePermissionDomainService;

        public UserSystemProfileService(
        IUserSystemProfileDomainService UserSystemProfileDomainService,
        IMapper mapper, ISystemProfilePermissionDomainService systemProfilePermissionDomainService) : base(UserSystemProfileDomainService, mapper)
        {
            _systemProfilePermissionDomainService = systemProfilePermissionDomainService;
        }

        public async Task<IEnumerable<UserSystemProfileDto>> GetAllBySystemProfileWithInfoAsync(string profileName)
        {
            var entities = await _domainService.GetAllBySystemProfileWithInfoAsync(profileName);
            return _mapper.Map<IEnumerable<UserSystemProfileDto>>(entities);
        }


        public async Task<IEnumerable<UserSystemProfileDto>> GetAllByUserWithInfoAsync(int userId)
        {
            var entities = await _domainService.GetAllByUserWithInfoAsync(userId);
            return _mapper.Map<IEnumerable<UserSystemProfileDto>>(entities);
        }

        public async Task<IEnumerable<UserSystemProfileDto>> GetAllWithInfoAsync()
        {
            var entities = await _domainService.GetAllWithInfoAsync();
            return _mapper.Map<IEnumerable<UserSystemProfileDto>>(entities);
        }


        public ICollection<PermissionDto> GetPermissionListByUser(int id, string type)
        {
            ICollection<UserSystemProfile> userSystemProfiles = _domainService.GetByUserId(id);
            ICollection<PermissionDto> permissions = _mapper.Map<ICollection<PermissionDto>>(_systemProfilePermissionDomainService.GetBySystemProfilesId(userSystemProfiles.Select(s => s.SystemProfileId).ToList(), type));
            return permissions;
        }

        public ICollection<PermissionDto> GetPermissionListByUser(int userId, string type, int profileId)
        {
            ICollection<UserSystemProfile> userSystemProfiles = _domainService.GetByUserId(userId);
            if (userSystemProfiles.Any(a => a.SystemProfileId == profileId))
            {
                ICollection<PermissionDto> permissions = _mapper.Map<ICollection<PermissionDto>>(_systemProfilePermissionDomainService.GetBySystemProfilesId(new List<int>() { profileId}, type));
                return permissions;
            }

            return null;
        }
    }
}


