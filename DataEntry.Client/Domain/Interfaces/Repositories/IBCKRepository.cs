using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IBCKRepository : IRepository<BCK>
    {
        /// <summary>
        /// Busca BCK por cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>BCK do cliente ou null se não existir</returns>
        Task<BCK?> GetByClientAsync(int clientId);

        Task<BCK?> GetCurrentBCKAsync(int clientId);
    }
}
