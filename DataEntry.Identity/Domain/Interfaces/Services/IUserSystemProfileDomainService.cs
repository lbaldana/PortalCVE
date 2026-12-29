using DataEntry.Identity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Interfaces.Services
{
    public interface IUserSystemProfileDomainService : IGenericDomainService<UserSystemProfile>
    {
        Task<IEnumerable<UserSystemProfile>> GetAllBySystemProfileWithInfoAsync(string profileName);
        Task<IEnumerable<UserSystemProfile>> GetAllByUserWithInfoAsync(int userId);
        Task<IEnumerable<UserSystemProfile>> GetAllWithInfoAsync();
        ICollection<UserSystemProfile> GetByUserId(int id);
    }
}


