using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Domain.Services
{
    public class PrivacyPolicyDomainService(
        IPrivacyPolicyRepository PrivacyPolicyRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<PrivacyPolicy>(PrivacyPolicyRepository, unitOfWork), IPrivacyPolicyDomainService
    {
        private IPrivacyPolicyRepository _PrivacyPolicyRepository = PrivacyPolicyRepository ?? throw new ArgumentNullException(nameof(PrivacyPolicyRepository));

        public Task<IEnumerable<PrivacyPolicy>> GetAllWithInfoAsync()
        {
            return _PrivacyPolicyRepository.GetAllWithInfoAsync();
        }

        public Task<PrivacyPolicy> GetLastAsync()
        {
            return _PrivacyPolicyRepository.GetLastAsync();
        }
    }
}

