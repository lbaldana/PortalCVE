using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Domain.Services
{
    public class UserSystemProfileDomainService(
        IUserSystemProfileRepository UserSystemProfileRepository, 
        IUnitOfWork unitOfWork) : GenericDomainService<UserSystemProfile>(UserSystemProfileRepository, unitOfWork), IUserSystemProfileDomainService
    {
        private IUserSystemProfileRepository _UserSystemProfileRepository = UserSystemProfileRepository ?? throw new ArgumentNullException(nameof(UserSystemProfileRepository));


       
        public ICollection<UserSystemProfile> GetByUserId(int id)
        {
            return _UserSystemProfileRepository.GetByUserId(id);
        }

        public Task<IEnumerable<UserSystemProfile>> GetAllWithInfoAsync()
        {
            return _UserSystemProfileRepository.GetAllWithInfoAsync();
        }

        public Task<IEnumerable<UserSystemProfile>> GetAllBySystemProfileWithInfoAsync(string profileName)
        {
            return _UserSystemProfileRepository.GetAllBySystemProfileWithInfoAsync(profileName);
        }

        public Task<IEnumerable<UserSystemProfile>> GetAllByUserWithInfoAsync(int userId)
        {
            return _UserSystemProfileRepository.GetAllByUserWithInfoAsync(userId);
        }
    }
}


