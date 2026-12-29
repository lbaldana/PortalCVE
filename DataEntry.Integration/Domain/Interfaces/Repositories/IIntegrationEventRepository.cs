using DataEntry.Integration.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Integration.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface para repositório de IntegrationEvent
    /// </summary>
    public interface IIntegrationEventRepository : IRepository<IntegrationEvent>
    {
        /// <summary>
        /// Busca evento por código
        /// </summary>
        Task<IntegrationEvent?> GetByCodeAsync(string code);
        
        /// <summary>
        /// Busca eventos ativos
        /// </summary>
        Task<List<IntegrationEvent>> GetActiveAsync();
    }
}