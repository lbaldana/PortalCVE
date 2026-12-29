using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    /// <summary>
    /// Interface do serviço de domínio para operações de status de cliente
    /// </summary>
    public interface IClientStatusDomainService : IGenericDomainService<ClientStatus>
    {
        /// <summary>
        /// Busca todos os status de cliente ativos
        /// </summary>
        /// <returns>Lista de status ativos ordenados por SortOrder</returns>
        Task<IEnumerable<ClientStatus>> GetActiveAsync();

        /// <summary>
        /// Busca todas as opções de status de cliente ativas para dropdown
        /// </summary>
        /// <returns>Lista de opções de status ativas</returns>
        Task<IEnumerable<ClientStatus>> GetActiveClientStatusOptionsAsync();
    }
}