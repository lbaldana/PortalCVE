using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Notification.Domain.Entities;
using DataEntry.Notification.Domain.Enums;
using DataEntry.Notification.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class EmailTemplateRepository(DataEntryDbContext context) : GenericRepository<EmailTemplate>(context), IEmailTemplateRepository
    {
        public async Task<EmailTemplate?> GetByCodeAsync(string templateCode)
        {
            if (string.IsNullOrEmpty(templateCode))
                return null;

            return await _context.Set<EmailTemplate>()
                .FirstOrDefaultAsync(t => t.TemplateCode == templateCode && t.IsActive);
        }

        public async Task<IEnumerable<EmailTemplate>> GetActiveTemplatesAsync()
        {
            return await _context.Set<EmailTemplate>()
                .Where(t => t.IsActive &&
                           (t.ExpirationDate == null || t.ExpirationDate > DateTime.UtcNow) &&
                           (t.ActivationDate == null || t.ActivationDate <= DateTime.UtcNow))
                .OrderBy(t => t.EmailType)
                .ThenBy(t => t.TemplateName)
                .ToListAsync();
        }

        public async Task<IEnumerable<EmailTemplate>> GetByTypeAsync(EmailType emailType)
        {
            return await _context.Set<EmailTemplate>()
                .Where(t => t.EmailType == emailType && 
                           t.IsActive &&
                           (t.ExpirationDate == null || t.ExpirationDate > DateTime.UtcNow))
                .OrderBy(t => t.TemplateName)
                .ToListAsync();
        }

        public async Task<EmailTemplate?> GetDefaultTemplateAsync(EmailType emailType)
        {
            return await _context.Set<EmailTemplate>()
                .FirstOrDefaultAsync(t => t.EmailType == emailType && 
                                    t.IsDefault && 
                                    t.IsActive &&
                                    (t.ExpirationDate == null || t.ExpirationDate > DateTime.UtcNow));
        }
    }
} 