using Microsoft.Extensions.Logging;

namespace DataEntry.Shared.Common.Interfaces
{
    public interface IDataEntryLogger<T> : ILogger<T>
    {
        void LogUserAction(string action, object? data = null, string? userId = null);
        void LogBusinessEvent(string eventName, object? data = null);
        void LogSecurityEvent(string eventType, object? data = null, string? userId = null);
        void LogPerformance(string operation, TimeSpan duration, object? data = null);
        void LogBoundedContextEvent(string contextName, string eventName, object? data = null);
        void LogError(Exception ex, string message, object? data = null);
        void LogError(string message, object? data = null);
        void LogWarning(string message, object? data = null);
        void LogInformation(string message, object? data = null);
        void LogDebug(string message, object? data = null);
        void LogTrace(string message, object? data = null);
    }
}