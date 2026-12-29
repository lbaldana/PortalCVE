namespace DataEntry.Notification.Domain.Enums
{
    /// <summary>
    /// Status do email
    /// </summary>
    public enum EmailStatus : byte
    {
        Pending = 1,
        Processing = 2,
        Sent = 3,
        Delivered = 4,
        Failed = 5,
        Rejected = 6,
        Cancelled = 7
    }
} 