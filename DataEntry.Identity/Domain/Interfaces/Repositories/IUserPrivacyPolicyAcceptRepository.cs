using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Interfaces.Repositories
{
    public interface IUserPrivacyPolicyAcceptRepository : IRepository<UserPrivacyPolicyAccept>
    {
        Task<IEnumerable<UserPrivacyPolicyAccept>> GetAllWithInfoAsync();
        Task<bool> HasAcceptedLastPrivacyPolicy(int UserId, int PrivacyPolicyId);
    }
}



