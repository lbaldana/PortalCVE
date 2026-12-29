using DataEntry.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Application.Interfaces
{
    public interface IPrivacyPolicyService : IGenericApplicationService<PrivacyPolicyDto>
    {
        Task<IEnumerable<PrivacyPolicyDto>> GetAllWithInfoAsync();
        Task<PrivacyPolicyDto> GetLastAsync();
    }
}


