using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface para repositório de endereços de clientes
    /// </summary>
    public interface IClientAddressRepository : IRepository<ClientInfo>
    {
        /// <summary>
        /// Obtém o endereço de um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Entidade de endereço ou null se não encontrado</returns>
        Task<ClientInfo?> GetByClientIdAsync(int clientId);
    }
}
