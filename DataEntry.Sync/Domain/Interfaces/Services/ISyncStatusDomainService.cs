using DataEntry.Shared.Common.Interfaces;
using DataEntry.Sync.Domain.Entities;

namespace DataEntry.Sync.Domain.Interfaces.Services;

/// <summary>
/// Interface do serviço de domínio para SyncStatus
/// </summary>
public interface ISyncStatusDomainService : IGenericDomainService<SyncStatus>
{
    /// <summary>
    /// Atualiza ou cria status de sincronização para cliente
    /// </summary>
    Task<SyncStatus> UpdateOrCreateClientStatusAsync(int clientId, string system, int statusTypeId, string? errorMessage = null);

    /// <summary>
    /// Atualiza ou cria status de sincronização para oportunidade
    /// </summary>
    Task<SyncStatus> UpdateOrCreateOpportunityStatusAsync(int opportunityId, string system, int statusTypeId, string? errorMessage = null);

    /// <summary>
    /// Marca sincronização como bem-sucedida
    /// </summary>
    Task MarkAsSuccessfulAsync(int clientId, string system);

    /// <summary>
    /// Marca sincronização como bem-sucedida para oportunidade
    /// </summary>
    Task MarkOpportunityAsSuccessfulAsync(int opportunityId, string system);

    /// <summary>
    /// Marca sincronização como com erro
    /// </summary>
    Task MarkAsErrorAsync(int clientId, string system, string errorMessage);

    /// <summary>
    /// Marca sincronização como com erro para oportunidade
    /// </summary>
    Task MarkOpportunityAsErrorAsync(int opportunityId, string system, string errorMessage);

    /// <summary>
    /// Incrementa contador de tentativas
    /// </summary>
    Task IncrementRetryCountAsync(int clientId, string system);

    /// <summary>
    /// Incrementa contador de tentativas para oportunidade
    /// </summary>
    Task IncrementOpportunityRetryCountAsync(int opportunityId, string system);

    /// <summary>
    /// Obtém status geral de sincronização de um cliente
    /// </summary>
    Task<string> GetClientOverallStatusAsync(int clientId);

    /// <summary>
    /// Obtém status geral de sincronização de uma oportunidade
    /// </summary>
    Task<string> GetOpportunityOverallStatusAsync(int opportunityId);
} 