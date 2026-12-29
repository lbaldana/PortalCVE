using DataEntry.Notification.Domain.Entities;
using DataEntry.Notification.Domain.Enums;
using DataEntry.Notification.Domain.Interfaces.Services;
using DataEntry.Notification.Domain.Interfaces.Repositories;
using DataEntry.Shared.Common.Services;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Notification.Domain.Services
{
    /// <summary>
    /// Serviço de domínio para templates de email
    /// </summary>
    public class EmailTemplateDomainService(
        IEmailTemplateRepository emailTemplateRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<EmailTemplate>(emailTemplateRepository, unitOfWork), IEmailTemplateDomainService
    {
        private readonly IEmailTemplateRepository _emailTemplateRepository = emailTemplateRepository ?? throw new ArgumentNullException(nameof(emailTemplateRepository));

        public async Task<EmailTemplate?> GetByCodeAsync(string templateCode)
        {
            if (string.IsNullOrEmpty(templateCode))
                return null;

            var template = await _emailTemplateRepository.GetByCodeAsync(templateCode);
            
            // Aplicar regras de domínio - verificar se template está ativo e válido
            if (template != null && template.IsActive && 
                (template.ExpirationDate == null || template.ExpirationDate > DateTime.UtcNow))
            {
                return template;
            }

            return null;
        }

        public async Task<IEnumerable<EmailTemplate>> GetActiveTemplatesAsync()
        {
            var templates = await _emailTemplateRepository.GetActiveTemplatesAsync();
            
            // Aplicar regras de domínio - filtrar templates válidos
            return templates.Where(t => 
                t.IsActive && 
                !string.IsNullOrEmpty(t.Subject) &&
                (t.ExpirationDate == null || t.ExpirationDate > DateTime.UtcNow) &&
                (t.ActivationDate == null || t.ActivationDate <= DateTime.UtcNow));
        }

        public async Task<IEnumerable<EmailTemplate>> GetByTypeAsync(EmailType emailType)
        {
            var templates = await _emailTemplateRepository.GetByTypeAsync(emailType);
            
            // Aplicar regras de domínio - apenas templates ativos para o tipo
            return templates.Where(t => 
                t.IsActive && 
                t.EmailType == emailType &&
                (t.ExpirationDate == null || t.ExpirationDate > DateTime.UtcNow));
        }

        public async Task<EmailTemplate?> GetDefaultTemplateAsync(EmailType emailType)
        {
            var template = await _emailTemplateRepository.GetDefaultTemplateAsync(emailType);
            
            // Aplicar regras de domínio - verificar se template padrão está válido
            if (template != null && template.IsActive && template.IsDefault &&
                template.EmailType == emailType &&
                (template.ExpirationDate == null || template.ExpirationDate > DateTime.UtcNow))
            {
                return template;
            }

            return null;
        }
    }
} 