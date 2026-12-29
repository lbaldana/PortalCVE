using DataEntry.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Application.Interfaces
{
    public interface IUserAlertNotificationService : IGenericApplicationService<UserAlertNotificationDto>
    {
        Task<IEnumerable<UserAlertNotificationDto>> GetAllByUser(int userId, int limit);
        Task<IEnumerable<UserAlertNotificationDto>> GetAllWithInfoAsync();
        Task<UserAlertNotificationDto> GetByIdWithInfoAsync(int id);
        Task MarkAsRead(UserAlertNotificationDto dto);
    }
}


