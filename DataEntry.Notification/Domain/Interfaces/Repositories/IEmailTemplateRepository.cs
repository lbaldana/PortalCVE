using DataEntry.Notification.Domain.Entities;
using DataEntry.Notification.Domain.Enums;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Notification.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface do repositório de templates de email
    /// </summary>
    public interface IEmailTemplateRepository : IRepository<EmailTemplate>
    {
        Task<EmailTemplate?> GetByCodeAsync(string templateCode);
        
        Task<IEnumerable<EmailTemplate>> GetActiveTemplatesAsync();
        
        Task<IEnumerable<EmailTemplate>> GetByTypeAsync(EmailType emailType);
        
        Task<EmailTemplate?> GetDefaultTemplateAsync(EmailType emailType);
    }
} 