namespace DataEntry.Notification.Domain.Enums
{
    /// <summary>
    /// Códigos de templates de email padrão do sistema
    /// </summary>
    public enum EmailTemplateCode
    {
        // === AUTENTICAÇÃO ===
        WelcomeUser = 1,              // WELCOME_USER
        PasswordReset = 2,            // PASSWORD_RESET
        AccountActivation = 3,        // ACCOUNT_ACTIVATION
        AccountLocked = 4,            // ACCOUNT_LOCKED
        
        // === CLIENTE ===
        WelcomeClient = 10,           // WELCOME_CLIENT
        ClientRegistered = 11,        // CLIENT_REGISTERED
        ClientDataUpdated = 12,       // CLIENT_DATA_UPDATED
        
        // === OPORTUNIDADE ===
        OpportunityCreated = 20,      // OPPORTUNITY_CREATED
        OpportunityStatusChanged = 21, // OPPORTUNITY_STATUS_CHANGED
        OpportunityAssigned = 22,     // OPPORTUNITY_ASSIGNED
        OpportunityDeadline = 23,     // OPPORTUNITY_DEADLINE
        
        // === RELATÓRIOS ===
        DailyReport = 30,             // DAILY_REPORT
        WeeklyReport = 31,            // WEEKLY_REPORT
        MonthlyReport = 32,           // MONTHLY_REPORT
        CustomReport = 33,            // CUSTOM_REPORT
        
        // === SISTEMA ===
        SystemMaintenance = 40,       // SYSTEM_MAINTENANCE
        SystemError = 41,             // SYSTEM_ERROR
        DataBackupCompleted = 42,     // DATA_BACKUP_COMPLETED
        
        // === WORKFLOW ===
        WorkflowApprovalRequest = 50, // WORKFLOW_APPROVAL_REQUEST
        WorkflowApproved = 51,        // WORKFLOW_APPROVED
        WorkflowRejected = 52,        // WORKFLOW_REJECTED
        
        // === MARKETING ===
        Newsletter = 60,              // NEWSLETTER
        ProductUpdate = 61,           // PRODUCT_UPDATE
        EventInvitation = 62,         // EVENT_INVITATION


        //// === CADASTRO CLIENTE ===
        CR_DRAFT = 1001,
        CR_PENDING_CENTRAL_REGISTRATION = 1002,//PENDENTE_CENTRAL_CADASTRO
        CR_IN_REVIEW = 1003,            //EM_REVISÃO
        CR_CANCELED = 1004              //CANCELADO


    }
} 