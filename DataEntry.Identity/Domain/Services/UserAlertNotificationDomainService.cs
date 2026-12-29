using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;
using DataEntry.Identity.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Identity.Domain.Services
{
    public class UserAlertNotificationDomainService(
        IUserAlertNotificationRepository UserAlertNotificationRepository, 
        IUnitOfWork unitOfWork) : GenericDomainService<UserAlertNotification>(UserAlertNotificationRepository, unitOfWork), IUserAlertNotificationDomainService
    {
        private IUserAlertNotificationRepository _UserAlertNotificationRepository = UserAlertNotificationRepository ?? throw new ArgumentNullException(nameof(UserAlertNotificationRepository));

        public Task<IEnumerable<UserAlertNotification>> GetAllByUser(int userId, int limit)
        {
            return _UserAlertNotificationRepository.GetAllByUser(userId,limit);
        }

        public Task<IEnumerable<UserAlertNotification>> GetAllWithInfoAsync()
        {
            return _UserAlertNotificationRepository.GetAllWithInfoAsync();
        }

        public Task<UserAlertNotification> GetByIdWithInfoAsync(int id)
        {
            return _UserAlertNotificationRepository.GetByIdWithInfoAsync(id);
        }

        public virtual async Task MarkAsRead(UserAlertNotification entity)
        {
            UserAlertNotification userAlertNotification = await GetByIdAsync(entity.Id);
            userAlertNotification.ReadDate = DateTime.Now;
            await _UserAlertNotificationRepository.UpdateAsync(userAlertNotification);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}


