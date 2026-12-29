using DataEntry.Shared.Common.Interfaces;
using DataEntry.Sync.Domain.Entities;

namespace DataEntry.Sync.Domain.Interfaces.Repositories;

/// <summary>
/// Interface do repositório para SyncStatus
/// </summary>
public interface ISyncStatusRepository : IRepository<SyncStatus>
{
    /// <summary>
    /// Busca status de sincronização por cliente e sistema
    /// </summary>
    Task<SyncStatus?> GetByClientAndSystemAsync(int clientId, string system);

    /// <summary>
    /// Busca status de sincronização por oportunidade e sistema
    /// </summary>
    Task<SyncStatus?> GetByOpportunityAndSystemAsync(int opportunityId, string system);

    /// <summary>
    /// Busca todos os status de sincronização de um cliente
    /// </summary>
    Task<IEnumerable<SyncStatus>> GetByClientAsync(int clientId);

    /// <summary>
    /// Busca todos os status de sincronização de uma oportunidade
    /// </summary>
    Task<IEnumerable<SyncStatus>> GetByOpportunityAsync(int opportunityId);

    /// <summary>
    /// Busca status de sincronização por sistema
    /// </summary>
    Task<IEnumerable<SyncStatus>> GetBySystemAsync(string system);

    /// <summary>
    /// Busca status de sincronização com erro
    /// </summary>
    Task<IEnumerable<SyncStatus>> GetWithErrorsAsync();

    /// <summary>
    /// Busca status de sincronização pendentes
    /// </summary>
    Task<IEnumerable<SyncStatus>> GetPendingAsync();
} 