using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Interfaces.Services
{
    public interface IUserPrivacyPolicyAcceptDomainService : IGenericDomainService<UserPrivacyPolicyAccept>
    {
        Task<IEnumerable<UserPrivacyPolicyAccept>> GetAllWithInfoAsync();
        Task<bool> HasAcceptedLastPrivacyPolicy(int UserId);
    }
}



