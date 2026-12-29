using Microsoft.Extensions.Logging;

namespace DataEntry.Shared.Common.Extensions
{
    public static class LoggingExtensions
    {
        public static void LogIdentityEvent(this ILogger logger, string eventType, string? email = null, object? data = null)
        {
            logger.LogInformation("[IDENTITY] {EventType} | Email: {Email} | Data: {@Data}",
                eventType, email, data);
        }

        public static void LogSecurityWarning(this ILogger logger, string eventType, string? userId = null, object? data = null)
        {
            logger.LogWarning("[SECURITY] {EventType} | UserId: {UserId} | Data: {@Data}",
                eventType, userId, data);
        }

        public static void LogBusinessRule(this ILogger logger, string rule, bool success, object? data = null)
        {
            var level = success ? LogLevel.Information : LogLevel.Warning;
            logger.Log(level, "[BUSINESS] Rule: {Rule} | Success: {Success} | Data: {@Data}",
                rule, success, data);
        }

        public static void LogPerformanceMetric(this ILogger logger, string operation, TimeSpan duration, object? data = null)
        {
            logger.LogInformation("[PERFORMANCE] {Operation} | Duration: {Duration}ms | Data: {@Data}",
                operation, duration.TotalMilliseconds, data);
        }
    }
}