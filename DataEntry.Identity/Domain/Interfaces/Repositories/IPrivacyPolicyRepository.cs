using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Interfaces.Repositories
{
    public interface IPrivacyPolicyRepository : IRepository<PrivacyPolicy>
    {
        Task<IEnumerable<PrivacyPolicy>> GetAllWithInfoAsync();
        Task<PrivacyPolicy> GetLastAsync();
    }
}


