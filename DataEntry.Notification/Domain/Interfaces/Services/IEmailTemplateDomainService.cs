using DataEntry.Notification.Domain.Entities;
using DataEntry.Notification.Domain.Enums;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Notification.Domain.Interfaces.Services
{
    /// <summary>
    /// Interface do serviço de domínio para templates de email
    /// </summary>
    public interface IEmailTemplateDomainService : IGenericDomainService<EmailTemplate>
    {
        // Métodos específicos do domínio Email Template
        Task<EmailTemplate?> GetByCodeAsync(string templateCode);
        
        Task<IEnumerable<EmailTemplate>> GetActiveTemplatesAsync();
        
        Task<IEnumerable<EmailTemplate>> GetByTypeAsync(EmailType emailType);
        
        Task<EmailTemplate?> GetDefaultTemplateAsync(EmailType emailType);
    }
} 