using DataEntry.Shared.Common.Interfaces;
using DataEntry.Sync.Domain.Entities;
using DataEntry.Sync.Domain.Enums;

namespace DataEntry.Sync.Domain.Interfaces.Services;

/// <summary>
/// Interface do serviço de domínio para SyncHistory
/// </summary>
public interface ISyncHistoryDomainService : IGenericDomainService<SyncHistory>
{
    /// <summary>
    /// Registra evento de sincronização para cliente
    /// </summary>
    Task<SyncHistory> LogClientEventAsync(int clientId, string system, SyncEventType eventType, int statusTypeId, string? errorMessage = null, string? details = null);

    /// <summary>
    /// Registra evento de sincronização para oportunidade
    /// </summary>
    Task<SyncHistory> LogOpportunityEventAsync(int opportunityId, string system, SyncEventType eventType, int statusTypeId, string? errorMessage = null, string? details = null);

    /// <summary>
    /// Registra início de sincronização
    /// </summary>
    Task<SyncHistory> LogSyncStartedAsync(int clientId, string system);

    /// <summary>
    /// Registra início de sincronização para oportunidade
    /// </summary>
    Task<SyncHistory> LogOpportunitySyncStartedAsync(int opportunityId, string system);

    /// <summary>
    /// Registra sincronização concluída com sucesso
    /// </summary>
    Task<SyncHistory> LogSyncCompletedAsync(int clientId, string system);

    /// <summary>
    /// Registra sincronização concluída com sucesso para oportunidade
    /// </summary>
    Task<SyncHistory> LogOpportunitySyncCompletedAsync(int opportunityId, string system);

    /// <summary>
    /// Registra erro de sincronização
    /// </summary>
    Task<SyncHistory> LogSyncErrorAsync(int clientId, string system, string errorMessage, int retryCount = 0);

    /// <summary>
    /// Registra erro de sincronização para oportunidade
    /// </summary>
    Task<SyncHistory> LogOpportunitySyncErrorAsync(int opportunityId, string system, string errorMessage, int retryCount = 0);

    /// <summary>
    /// Registra tentativa de retry
    /// </summary>
    Task<SyncHistory> LogSyncRetryAsync(int clientId, string system, int retryCount, string? details = null);

    /// <summary>
    /// Registra tentativa de retry para oportunidade
    /// </summary>
    Task<SyncHistory> LogOpportunitySyncRetryAsync(int opportunityId, string system, int retryCount, string? details = null);

    /// <summary>
    /// Obtém histórico resumido de um cliente
    /// </summary>
    Task<IEnumerable<SyncHistory>> GetClientSummaryAsync(int clientId, int limit = 10);

    /// <summary>
    /// Obtém histórico resumido de uma oportunidade
    /// </summary>
    Task<IEnumerable<SyncHistory>> GetOpportunitySummaryAsync(int opportunityId, int limit = 10);
} 