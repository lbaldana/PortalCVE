using DataEntry.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Application.Interfaces
{
    public interface IUserPrivacyPolicyAcceptService : IGenericApplicationService<UserPrivacyPolicyAcceptDto>
    {
        Task<IEnumerable<UserPrivacyPolicyAcceptDto>> GetAllWithInfoAsync();
        Task<bool> HasAcceptedLastPrivacyPolicy(int userID);
    }
}



