using DataEntry.Integration.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Integration.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface para repositório de IntegrationStatus
    /// </summary>
    public interface IIntegrationStatusRepository : IRepository<IntegrationStatus>
    {
        /// <summary>
        /// Busca status por código
        /// </summary>
        Task<IntegrationStatus?> GetByCodeAsync(string code);
        
        /// <summary>
        /// Busca status ativos
        /// </summary>
        Task<List<IntegrationStatus>> GetActiveAsync();
        
        /// <summary>
        /// Busca status de sucesso
        /// </summary>
        Task<List<IntegrationStatus>> GetSuccessStatusAsync();
    }
}