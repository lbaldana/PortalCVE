using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Notification.Domain.Entities;
using DataEntry.Notification.Domain.Enums;
using DataEntry.Notification.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class EmailMessageRepository(DataEntryDbContext context) : GenericRepository<EmailMessage>(context), IEmailMessageRepository
    {
        public async Task<(IEnumerable<EmailMessage> Messages, int TotalCount)> SearchEmailsAsync(
            EmailStatus? status = null,
            EmailType? emailType = null,
            string? toEmail = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int page = 1,
            int pageSize = 50)
        {
            var query = _context.Set<EmailMessage>().AsQueryable();

            // Filtros
            if (status.HasValue)
                query = query.Where(e => e.Status == status.Value);

            if (emailType.HasValue)
                query = query.Where(e => e.EmailType == emailType.Value);

            if (!string.IsNullOrEmpty(toEmail))
                query = query.Where(e => EF.Functions.Like(e.ToEmail, $"%{toEmail}%"));

            if (fromDate.HasValue)
                query = query.Where(e => e.CreatedDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(e => e.CreatedDate <= toDate.Value);

            var totalCount = await query.CountAsync();

            var messages = await query
                .OrderByDescending(e => e.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (messages, totalCount);
        }

        public async Task<IEnumerable<EmailMessage>> GetPendingEmailsAsync()
        {
            return await _context.Set<EmailMessage>()
                .Where(e => e.Status == EmailStatus.Pending &&
                           (e.ScheduledDate == null || e.ScheduledDate <= DateTime.UtcNow))
                .OrderBy(e => e.Priority)
                .ThenBy(e => e.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<EmailMessage>> GetFailedEmailsForRetryAsync()
        {
            return await _context.Set<EmailMessage>()
                .Where(e => e.Status == EmailStatus.Failed &&
                           e.RetryCount < e.MaxRetries &&
                           (e.NextRetryDate == null || e.NextRetryDate <= DateTime.UtcNow))
                .OrderBy(e => e.Priority)
                .ThenBy(e => e.NextRetryDate)
                .ToListAsync();
        }
    }
} 