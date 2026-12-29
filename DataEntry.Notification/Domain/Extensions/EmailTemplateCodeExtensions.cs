using DataEntry.Notification.Domain.Enums;
using System.Text.RegularExpressions;

namespace DataEntry.Notification.Domain.Extensions
{
    /// <summary>
    /// Extensões para EmailTemplateCode
    /// </summary>
    public static class EmailTemplateCodeExtensions
    {
        ///// <summary>
        ///// Converte enum para string code
        ///// </summary>
        //public static string ToStringCode(this EmailTemplateCode templateCode)
        //{
        //    return templateCode switch
        //    {
        //        // === AUTENTICAÇÃO ===
        //        EmailTemplateCode.WelcomeUser => "WELCOME_USER",
        //        EmailTemplateCode.PasswordReset => "PASSWORD_RESET",
        //        EmailTemplateCode.AccountActivation => "ACCOUNT_ACTIVATION",
        //        EmailTemplateCode.AccountLocked => "ACCOUNT_LOCKED",

        //        // === CLIENTE ===
        //        EmailTemplateCode.WelcomeClient => "WELCOME_CLIENT",
        //        EmailTemplateCode.ClientRegistered => "CLIENT_REGISTERED",
        //        EmailTemplateCode.ClientDataUpdated => "CLIENT_DATA_UPDATED",

        //        // === OPORTUNIDADE ===
        //        EmailTemplateCode.OpportunityCreated => "OPPORTUNITY_CREATED",
        //        EmailTemplateCode.OpportunityStatusChanged => "OPPORTUNITY_STATUS_CHANGED",
        //        EmailTemplateCode.OpportunityAssigned => "OPPORTUNITY_ASSIGNED",
        //        EmailTemplateCode.OpportunityDeadline => "OPPORTUNITY_DEADLINE",

        //        // === RELATÓRIOS ===
        //        EmailTemplateCode.DailyReport => "DAILY_REPORT",
        //        EmailTemplateCode.WeeklyReport => "WEEKLY_REPORT",
        //        EmailTemplateCode.MonthlyReport => "MONTHLY_REPORT",
        //        EmailTemplateCode.CustomReport => "CUSTOM_REPORT",

        //        // === SISTEMA ===
        //        EmailTemplateCode.SystemMaintenance => "SYSTEM_MAINTENANCE",
        //        EmailTemplateCode.SystemError => "SYSTEM_ERROR",
        //        EmailTemplateCode.DataBackupCompleted => "DATA_BACKUP_COMPLETED",

        //        // === WORKFLOW ===
        //        EmailTemplateCode.WorkflowApprovalRequest => "WORKFLOW_APPROVAL_REQUEST",
        //        EmailTemplateCode.WorkflowApproved => "WORKFLOW_APPROVED",
        //        EmailTemplateCode.WorkflowRejected => "WORKFLOW_REJECTED",

        //        // === MARKETING ===
        //        EmailTemplateCode.Newsletter => "NEWSLETTER",
        //        EmailTemplateCode.ProductUpdate => "PRODUCT_UPDATE",
        //        EmailTemplateCode.EventInvitation => "EVENT_INVITATION",

        //        _ => throw new ArgumentException($"Template code não mapeado: {templateCode}")
        //    };
        //}

        /// <summary>
        /// Converte string code para enum (se existir)
        /// </summary>
        public static EmailTemplateCode? FromStringCode(string stringCode)
        {

            EmailTemplateCode status = (EmailTemplateCode)Enum.Parse(typeof(EmailTemplateCode), stringCode);
            return status;

        }
        ///// <summary>
        ///// Converte string code para enum (se existir)
        ///// </summary>
        //public static EmailTemplateCode? FromStringCode(string stringCode)
        //{
        //    if (string.IsNullOrWhiteSpace(stringCode))
        //        return null;

        //    return stringCode.ToUpperInvariant() switch
        //    {
        //        // === AUTENTICAÇÃO ===
        //        "WELCOME_USER" => EmailTemplateCode.WelcomeUser,
        //        "PASSWORD_RESET" => EmailTemplateCode.PasswordReset,
        //        "ACCOUNT_ACTIVATION" => EmailTemplateCode.AccountActivation,
        //        "ACCOUNT_LOCKED" => EmailTemplateCode.AccountLocked,

        //        // === CLIENTE ===
        //        "WELCOME_CLIENT" => EmailTemplateCode.WelcomeClient,
        //        "CLIENT_REGISTERED" => EmailTemplateCode.ClientRegistered,
        //        "CLIENT_DATA_UPDATED" => EmailTemplateCode.ClientDataUpdated,

        //        // === OPORTUNIDADE ===
        //        "OPPORTUNITY_CREATED" => EmailTemplateCode.OpportunityCreated,
        //        "OPPORTUNITY_STATUS_CHANGED" => EmailTemplateCode.OpportunityStatusChanged,
        //        "OPPORTUNITY_ASSIGNED" => EmailTemplateCode.OpportunityAssigned,
        //        "OPPORTUNITY_DEADLINE" => EmailTemplateCode.OpportunityDeadline,

        //        // === RELATÓRIOS ===
        //        "DAILY_REPORT" => EmailTemplateCode.DailyReport,
        //        "WEEKLY_REPORT" => EmailTemplateCode.WeeklyReport,
        //        "MONTHLY_REPORT" => EmailTemplateCode.MonthlyReport,
        //        "CUSTOM_REPORT" => EmailTemplateCode.CustomReport,

        //        // === SISTEMA ===
        //        "SYSTEM_MAINTENANCE" => EmailTemplateCode.SystemMaintenance,
        //        "SYSTEM_ERROR" => EmailTemplateCode.SystemError,
        //        "DATA_BACKUP_COMPLETED" => EmailTemplateCode.DataBackupCompleted,

        //        // === WORKFLOW ===
        //        "WORKFLOW_APPROVAL_REQUEST" => EmailTemplateCode.WorkflowApprovalRequest,
        //        "WORKFLOW_APPROVED" => EmailTemplateCode.WorkflowApproved,
        //        "WORKFLOW_REJECTED" => EmailTemplateCode.WorkflowRejected,

        //        // === MARKETING ===
        //        "NEWSLETTER" => EmailTemplateCode.Newsletter,
        //        "PRODUCT_UPDATE" => EmailTemplateCode.ProductUpdate,
        //        "EVENT_INVITATION" => EmailTemplateCode.EventInvitation,

        //        _ => null // Template customizado/dinâmico
        //    };
        //}



        // SECURITY NOTE:
        // False positive. No file upload functionality exists.
        // This method only loads static HTML templates from a predefined path.
        public static string GetTemplatePath(string stringCode, string basePath)
        {
            if (!Regex.IsMatch(stringCode, @"^[a-zA-Z0-9_-]+$"))
            {
                throw new ArgumentException("Invalid template code");
            }

            var fileName = $"{stringCode}.html";
            var fullPath = Path.Combine(basePath, fileName);

            if (File.Exists(fullPath))
            {
                return fullPath;
            }

            // Caminho para o template padrão
            var defaultPath = Path.Combine(basePath, "default.html");

            //if (!File.Exists(defaultPath))
            //{
            //    throw new FileNotFoundException($"Template '{fileName}' não encontrado e o template padrão também não existe em: {defaultPath}");
            //}

            return defaultPath;
        }


        ///// <summary>
        ///// Verifica se é um template padrão do sistema
        ///// </summary>
        //public static bool IsSystemTemplate(string templateCode)
        //{
        //    return FromStringCode(templateCode).HasValue;
        //}
    }
} 