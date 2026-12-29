using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Interfaces.Services
{
    public interface IPrivacyPolicyDomainService : IGenericDomainService<PrivacyPolicy>
    {
        Task<IEnumerable<PrivacyPolicy>> GetAllWithInfoAsync();
        Task<PrivacyPolicy> GetLastAsync();
    }
}


