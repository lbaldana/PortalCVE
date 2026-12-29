using DataEntry.Notification.Domain.Entities;
using DataEntry.Notification.Domain.Enums;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Notification.Domain.Interfaces.Services
{
    /// <summary>
    /// Interface do serviço de domínio para mensagens de email
    /// </summary>
    public interface IEmailMessageDomainService : IGenericDomainService<EmailMessage>
    {
        // Métodos específicos do domínio Email Message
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