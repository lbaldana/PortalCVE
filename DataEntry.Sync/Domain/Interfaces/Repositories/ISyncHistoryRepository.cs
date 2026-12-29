using DataEntry.Shared.Common.Interfaces;
using DataEntry.Sync.Domain.Entities;

namespace DataEntry.Sync.Domain.Interfaces.Repositories;

/// <summary>
/// Interface do repositório para SyncHistory
/// </summary>
public interface ISyncHistoryRepository : IRepository<SyncHistory>
{
    /// <summary>
    /// Busca histórico de sincronização por cliente
    /// </summary>
    Task<IEnumerable<SyncHistory>> GetByClientAsync(int clientId, int? limit = null);

    /// <summary>
    /// Busca histórico de sincronização por oportunidade
    /// </summary>
    Task<IEnumerable<SyncHistory>> GetByOpportunityAsync(int opportunityId, int? limit = null);

    /// <summary>
    /// Busca histórico de sincronização por cliente e sistema
    /// </summary>
    Task<IEnumerable<SyncHistory>> GetByClientAndSystemAsync(int clientId, string system, int? limit = null);

    /// <summary>
    /// Busca histórico de sincronização por oportunidade e sistema
    /// </summary>
    Task<IEnumerable<SyncHistory>> GetByOpportunityAndSystemAsync(int opportunityId, string system, int? limit = null);

    /// <summary>
    /// Busca histórico de sincronização por sistema
    /// </summary>
    Task<IEnumerable<SyncHistory>> GetBySystemAsync(string system, int? limit = null);

    /// <summary>
    /// Busca histórico de sincronização por tipo de evento
    /// </summary>
    Task<IEnumerable<SyncHistory>> GetByEventTypeAsync(string eventType, int? limit = null);

    /// <summary>
    /// Busca histórico de sincronização por período
    /// </summary>
    Task<IEnumerable<SyncHistory>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int? limit = null);

    /// <summary>
    /// Busca histórico de sincronização com erro
    /// </summary>
    Task<IEnumerable<SyncHistory>> GetWithErrorsAsync(int? limit = null);
} 