using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Domain.Services
{
    public class UserPrivacyPolicyAcceptDomainService(
        IUserPrivacyPolicyAcceptRepository UserPrivacyPolicyAcceptRepository, 
        IPrivacyPolicyDomainService PrivacyPolicyDomainService,
        IUnitOfWork unitOfWork) : GenericDomainService<UserPrivacyPolicyAccept>(UserPrivacyPolicyAcceptRepository, unitOfWork), IUserPrivacyPolicyAcceptDomainService
    {
        private IUserPrivacyPolicyAcceptRepository _UserPrivacyPolicyAcceptRepository = UserPrivacyPolicyAcceptRepository ?? throw new ArgumentNullException(nameof(UserPrivacyPolicyAcceptRepository));
        private IPrivacyPolicyDomainService _privacyPolicyDomainService = PrivacyPolicyDomainService ?? throw new ArgumentNullException(nameof(PrivacyPolicyDomainService));


        public Task<IEnumerable<UserPrivacyPolicyAccept>> GetAllWithInfoAsync()
        {
            return _UserPrivacyPolicyAcceptRepository.GetAllWithInfoAsync();
        }

        public Task<bool> HasAcceptedLastPrivacyPolicy(int UserId)
        {
            PrivacyPolicy privacyPolicy = PrivacyPolicyDomainService.GetLastAsync().Result;
            return _UserPrivacyPolicyAcceptRepository.HasAcceptedLastPrivacyPolicy(UserId, privacyPolicy.Id);
        }
    }
}



