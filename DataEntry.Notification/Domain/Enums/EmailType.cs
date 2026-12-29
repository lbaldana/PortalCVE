namespace DataEntry.Notification.Domain.Enums
{
    /// <summary>
    /// Tipo do email
    /// </summary>
    public enum EmailType : byte
    {
        Transactional = 1,
        Marketing = 2,
        SystemNotification = 3,
        Report = 4,
        SecurityAlert = 5,
        WorkflowNotification = 6,
        Audit = 7
    }
} 