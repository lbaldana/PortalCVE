using DataEntry.Identity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Interfaces.Repositories
{
    public interface IUserAlertNotificationRepository : IRepository<UserAlertNotification>
    {
        Task<IEnumerable<UserAlertNotification>> GetAllByUser(int userId, int limit);
        Task<IEnumerable<UserAlertNotification>> GetAllWithInfoAsync();
        Task<UserAlertNotification> GetByIdWithInfoAsync(int id);
    }
}


