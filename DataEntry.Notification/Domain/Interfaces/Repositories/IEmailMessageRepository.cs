using DataEntry.Notification.Domain.Entities;
using DataEntry.Notification.Domain.Enums;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Notification.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface do repositório de mensagens de email
    /// </summary>
    public interface IEmailMessageRepository : IRepository<EmailMessage>
    {
        Task<(IEnumerable<EmailMessage> Messages, int TotalCount)> SearchEmailsAsync(
            EmailStatus? status = null,
            EmailType? emailType = null,
            string? toEmail = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int page = 1,
            int pageSize = 50);

        Task<IEnumerable<EmailMessage>> GetPendingEmailsAsync();
        
        Task<IEnumerable<EmailMessage>> GetFailedEmailsForRetryAsync();
    }
} 