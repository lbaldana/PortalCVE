using DataEntry.Application.DTOs;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Interfaces.Services
{
    public interface IUserAlertNotificationDomainService : IGenericDomainService<UserAlertNotification>
    {
        Task<IEnumerable<UserAlertNotification>> GetAllByUser(int userId, int limit);
        Task<IEnumerable<UserAlertNotification>> GetAllWithInfoAsync();
        Task<UserAlertNotification> GetByIdWithInfoAsync(int id);
        Task MarkAsRead(UserAlertNotification entity);
    }
}


