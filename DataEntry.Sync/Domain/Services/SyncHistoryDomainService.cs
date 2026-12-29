using DataEntry.Shared.Common.Services;
using DataEntry.Sync.Domain.Entities;
using DataEntry.Sync.Domain.Enums;
using DataEntry.Sync.Domain.Interfaces.Repositories;
using DataEntry.Sync.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Sync.Domain.Services;

/// <summary>
/// Implementação do serviço de domínio para SyncHistory
/// </summary>
public class SyncHistoryDomainService(
    ISyncHistoryRepository syncHistoryRepository,
    IUnitOfWork unitOfWork) : GenericDomainService<SyncHistory>(syncHistoryRepository, unitOfWork), ISyncHistoryDomainService
{
    private readonly ISyncHistoryRepository _syncHistoryRepository = syncHistoryRepository ?? throw new ArgumentNullException(nameof(syncHistoryRepository));

    public async Task<SyncHistory> LogClientEventAsync(int clientId, string system, SyncEventType eventType, int statusTypeId, string? errorMessage = null, string? details = null)
    {
        var history = new SyncHistory
        {
            ClientID = clientId,
            System = system,
            EventType = eventType.ToString(),
            SyncStatusTypeID = statusTypeId,
            SyncDate = DateTime.UtcNow,
            ErrorMessage = errorMessage,
            Details = details,
            RetryCount = 0,
            CreatedDate = DateTime.UtcNow
        };

        await _syncHistoryRepository.AddAsync(history);
        return history;
    }

    public async Task<SyncHistory> LogOpportunityEventAsync(int opportunityId, string system, SyncEventType eventType, int statusTypeId, string? errorMessage = null, string? details = null)
    {
        var history = new SyncHistory
        {
            OpportunityID = opportunityId,
            System = system,
            EventType = eventType.ToString(),
            SyncStatusTypeID = statusTypeId,
            SyncDate = DateTime.UtcNow,
            ErrorMessage = errorMessage,
            Details = details,
            RetryCount = 0,
            CreatedDate = DateTime.UtcNow
        };

        await _syncHistoryRepository.AddAsync(history);
        return history;
    }

    public async Task<SyncHistory> LogSyncStartedAsync(int clientId, string system)
    {
        // Assumindo que statusTypeId = 1 é "Pending"
        return await LogClientEventAsync(clientId, system, SyncEventType.SyncStarted, 1, details: "Sincronização iniciada");
    }

    public async Task<SyncHistory> LogOpportunitySyncStartedAsync(int opportunityId, string system)
    {
        // Assumindo que statusTypeId = 1 é "Pending"
        return await LogOpportunityEventAsync(opportunityId, system, SyncEventType.SyncStarted, 1, details: "Sincronização iniciada");
    }

    public async Task<SyncHistory> LogSyncCompletedAsync(int clientId, string system)
    {
        // Assumindo que statusTypeId = 2 é "Synced"
        return await LogClientEventAsync(clientId, system, SyncEventType.SyncCompleted, 2, details: "Sincronização concluída com sucesso");
    }

    public async Task<SyncHistory> LogOpportunitySyncCompletedAsync(int opportunityId, string system)
    {
        // Assumindo que statusTypeId = 2 é "Synced"
        return await LogOpportunityEventAsync(opportunityId, system, SyncEventType.SyncCompleted, 2, details: "Sincronização concluída com sucesso");
    }

    public async Task<SyncHistory> LogSyncErrorAsync(int clientId, string system, string errorMessage, int retryCount = 0)
    {
        // Assumindo que statusTypeId = 3 é "Error"
        var history = new SyncHistory
        {
            ClientID = clientId,
            System = system,
            EventType = SyncEventType.SyncError.ToString(),
            SyncStatusTypeID = 3,
            SyncDate = DateTime.UtcNow,
            ErrorMessage = errorMessage,
            Details = $"Erro na sincronização (tentativa {retryCount + 1})",
            RetryCount = retryCount,
            CreatedDate = DateTime.UtcNow
        };

        await _syncHistoryRepository.AddAsync(history);
        return history;
    }

    public async Task<SyncHistory> LogOpportunitySyncErrorAsync(int opportunityId, string system, string errorMessage, int retryCount = 0)
    {
        // Assumindo que statusTypeId = 3 é "Error"
        var history = new SyncHistory
        {
            OpportunityID = opportunityId,
            System = system,
            EventType = SyncEventType.SyncError.ToString(),
            SyncStatusTypeID = 3,
            SyncDate = DateTime.UtcNow,
            ErrorMessage = errorMessage,
            Details = $"Erro na sincronização (tentativa {retryCount + 1})",
            RetryCount = retryCount,
            CreatedDate = DateTime.UtcNow
        };

        await _syncHistoryRepository.AddAsync(history);
        return history;
    }

    public async Task<SyncHistory> LogSyncRetryAsync(int clientId, string system, int retryCount, string? details = null)
    {
        // Assumindo que statusTypeId = 1 é "Pending" (retry mantém como pendente)
        var historyDetails = details ?? $"Tentativa de retry #{retryCount}";
        return await LogClientEventAsync(clientId, system, SyncEventType.SyncRetry, 1, details: historyDetails);
    }

    public async Task<SyncHistory> LogOpportunitySyncRetryAsync(int opportunityId, string system, int retryCount, string? details = null)
    {
        // Assumindo que statusTypeId = 1 é "Pending" (retry mantém como pendente)
        var historyDetails = details ?? $"Tentativa de retry #{retryCount}";
        return await LogOpportunityEventAsync(opportunityId, system, SyncEventType.SyncRetry, 1, details: historyDetails);
    }

    public async Task<IEnumerable<SyncHistory>> GetClientSummaryAsync(int clientId, int limit = 10)
    {
        return await _syncHistoryRepository.GetByClientAsync(clientId, limit);
    }

    public async Task<IEnumerable<SyncHistory>> GetOpportunitySummaryAsync(int opportunityId, int limit = 10)
    {
        return await _syncHistoryRepository.GetByOpportunityAsync(opportunityId, limit);
    }
} 