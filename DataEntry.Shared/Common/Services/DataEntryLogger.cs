using DataEntry.Shared.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace DataEntry.Shared.Common.Services
{
    /// <summary>
    /// Implementação do logger customizado para DataEntry
    /// </summary>
    /// <typeparam name="T">Tipo da classe que está logando</typeparam>
    public class DataEntryLogger<T> : IDataEntryLogger<T>
    {
        private readonly ILogger<T> _logger;

        public DataEntryLogger(ILogger<T> logger)
        {
            _logger = logger;
        }

        public void LogUserAction(string action, object? data = null, string? userId = null)
        {
            _logger.LogInformation("User Action: {Action} | User: {UserId} | Data: {@Data}", 
                action, userId ?? "Unknown", data);
        }

        public void LogBusinessEvent(string eventName, object? data = null)
        {
            _logger.LogInformation("Business Event: {EventName} | Data: {@Data}", eventName, data);
        }

        public void LogSecurityEvent(string eventType, object? data = null, string? userId = null)
        {
            _logger.LogWarning("Security Event: {EventType} | User: {UserId} | Data: {@Data}", 
                eventType, userId ?? "Unknown", data);
        }

        public void LogPerformance(string operation, TimeSpan duration, object? data = null)
        {
            _logger.LogInformation("Performance: {Operation} | Duration: {Duration}ms | Data: {@Data}", 
                operation, duration.TotalMilliseconds, data);
        }

        public void LogBoundedContextEvent(string contextName, string eventName, object? data = null)
        {
            _logger.LogInformation("Bounded Context: {ContextName} | Event: {EventName} | Data: {@Data}", 
                contextName, eventName, data);
        }

        public void LogError(Exception ex, string message, object? data = null)
        {
            _logger.LogError(ex, "Error: {Message} | Data: {@Data}", message, data);
        }

        public void LogError(string message, object? data = null)
        {
            _logger.LogError("Error: {Message} | Data: {@Data}", message, data);
        }

        public void LogWarning(string message, object? data = null)
        {
            _logger.LogWarning("Warning: {Message} | Data: {@Data}", message, data);
        }

        public void LogInformation(string message, object? data = null)
        {
            _logger.LogInformation("Info: {Message} | Data: {@Data}", message, data);
        }

        public void LogDebug(string message, object? data = null)
        {
            _logger.LogDebug("Debug: {Message} | Data: {@Data}", message, data);
        }

        public void LogTrace(string message, object? data = null)
        {
            _logger.LogTrace("Trace: {Message} | Data: {@Data}", message, data);
        }

        // Implementação dos métodos do ILogger<T>
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => _logger.BeginScope(state);
        public bool IsEnabled(LogLevel logLevel) => _logger.IsEnabled(logLevel);
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) => 
            _logger.Log(logLevel, eventId, state, exception, formatter);
    }
} 