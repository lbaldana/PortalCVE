using DataEntry.Notification.Domain.Entities;
using DataEntry.Notification.Domain.Enums;
using DataEntry.Notification.Domain.Interfaces.Services;
using DataEntry.Notification.Domain.Interfaces.Repositories;
using DataEntry.Shared.Common.Services;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Notification.Domain.Services
{
    /// <summary>
    /// Serviço de domínio para mensagens de email
    /// </summary>
    public class EmailMessageDomainService(
        IEmailMessageRepository emailMessageRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<EmailMessage>(emailMessageRepository, unitOfWork), IEmailMessageDomainService
    {
        private readonly IEmailMessageRepository _emailMessageRepository = emailMessageRepository ?? throw new ArgumentNullException(nameof(emailMessageRepository));

        public async Task<(IEnumerable<EmailMessage> Messages, int TotalCount)> SearchEmailsAsync(
            EmailStatus? status = null,
            EmailType? emailType = null,
            string? toEmail = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int page = 1,
            int pageSize = 50)
        {
            // Chama método específico do repository
            var (messages, totalCount) = await _emailMessageRepository.SearchEmailsAsync(status, emailType, toEmail, fromDate, toDate, page, pageSize);

            // Aplicar regras de domínio se necessário
            var validMessages = messages.Where(m => !string.IsNullOrEmpty(m.ToEmail) && !string.IsNullOrEmpty(m.Subject));

            return (validMessages, totalCount);
        }

        public async Task<IEnumerable<EmailMessage>> GetPendingEmailsAsync()
        {
            var pendingEmails = await _emailMessageRepository.GetPendingEmailsAsync();
            
            // Aplicar regras de domínio - emails válidos para envio
            return pendingEmails.Where(e => 
                !string.IsNullOrEmpty(e.ToEmail) && 
                !string.IsNullOrEmpty(e.Subject) &&
                (e.ScheduledDate == null || e.ScheduledDate <= DateTime.UtcNow));
        }

        public async Task<IEnumerable<EmailMessage>> GetFailedEmailsForRetryAsync()
        {
            var failedEmails = await _emailMessageRepository.GetFailedEmailsForRetryAsync();
            
            // Aplicar regras de domínio - emails que podem ser reprocessados
            return failedEmails.Where(e => 
                e.RetryCount < e.MaxRetries &&
                (e.NextRetryDate == null || e.NextRetryDate <= DateTime.UtcNow));
        }
    }
} 