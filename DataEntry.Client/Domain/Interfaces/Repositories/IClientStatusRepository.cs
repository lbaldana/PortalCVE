using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface do repositório para operações de status de cliente
    /// </summary>
    public interface IClientStatusRepository : IRepository<ClientStatus>
    {
        /// <summary>
        /// Busca todos os status de cliente ativos
        /// </summary>
        /// <returns>Lista de status ativos ordenados por SortOrder</returns>
        Task<IEnumerable<ClientStatus>> GetActiveAsync();

        /// <summary>
        /// Busca status de cliente por código
        /// </summary>
        /// <param name="code">Código do status</param>
        /// <returns>Status do cliente ou null se não encontrado</returns>
        Task<ClientStatus?> GetByCodeAsync(string code);

        /// <summary>
        /// Busca status de cliente por ID
        /// </summary>
        /// <param name="id">ID do status</param>
        /// <returns>Status do cliente ou null se não encontrado</returns>
        Task<ClientStatus?> GetByIdAsync(int id);

        /// <summary>
        /// Busca todos os status de cliente ordenados por SortOrder
        /// </summary>
        /// <returns>Lista de todos os status ordenados</returns>
        Task<IEnumerable<ClientStatus>> GetAllOrderedAsync();
    }
}
