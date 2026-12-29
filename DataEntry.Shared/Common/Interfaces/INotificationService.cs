namespace DataEntry.Shared.Common.Interfaces
{
    /// <summary>
    /// Interface comum para serviços de notificação
    /// Permite que bounded contexts enviem notificações sem acoplamento direto
    /// </summary>
    public interface INotificationService
    {
        /// <summary>
        /// Envia email simples
        /// </summary>
        Task SendEmailAsync(string toEmail, string subject, string body, string? toName = null);

        /// <summary>
        /// Envia email usando template
        /// Use EmailTemplateCode.ToStringCode() para type safety com enums
        /// </summary>
        Task SendEmailFromTemplateAsync(string templateCode, string toEmail, object variables, string? toName = null);


        /// <summary>
        /// Envia email usando template
        /// Use EmailTemplateCode.ToStringCode() para type safety com enums
        /// </summary>
        Task SendChangeClientStatusAsync(int templateCode, Dictionary<string,string> emails, object variables, string currentEmail);

        /// <summary>
        /// Envia email transacional (alta prioridade)
        /// </summary>
        Task SendTransactionalEmailAsync(string toEmail, string subject, string body, string? toName = null);

        /// <summary>
        /// Envia email de segurança (crítico)
        /// </summary>
        Task SendSecurityAlertAsync(string toEmail, string subject, string body, string? toName = null);

        /// <summary>
        /// Agenda email para envio posterior
        /// </summary>
        Task ScheduleEmailAsync(string toEmail, string subject, string body, DateTime scheduledDate, string? toName = null);

        /// <summary>
        /// Envia email para múltiplos destinatários
        /// </summary>
        Task SendBulkEmailAsync(IEnumerable<string> toEmails, string subject, string body);
        Task SendChangeClientStatusAsync(int newStatusId, string appsettingsKey, object value, string currentEmail);
    }
} 