using DataEntry.Integration.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Integration.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface para repositório de IntegrationEntityType
    /// </summary>
    public interface IIntegrationEntityTypeRepository : IRepository<IntegrationEntityType>
    {
        /// <summary>
        /// Busca tipo de entidade por código
        /// </summary>
        Task<IntegrationEntityType?> GetByCodeAsync(string code);
        
        /// <summary>
        /// Busca tipos ativos
        /// </summary>
        Task<List<IntegrationEntityType>> GetActiveAsync();
    }
}