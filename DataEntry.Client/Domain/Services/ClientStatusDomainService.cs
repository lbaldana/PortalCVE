using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Client.Domain.Services
{
    /// <summary>
    /// Serviço de domínio para operações de status de cliente
    /// </summary>
    public class ClientStatusDomainService(
        IClientStatusRepository clientStatusRepository, 
        IUnitOfWork unitOfWork) : GenericDomainService<ClientStatus>(clientStatusRepository, unitOfWork), IClientStatusDomainService
    {
        private readonly IClientStatusRepository _clientStatusRepository = clientStatusRepository ?? throw new ArgumentNullException(nameof(clientStatusRepository));

        /// <summary>
        /// Busca todos os status de cliente ativos
        /// </summary>
        /// <returns>Lista de status ativos ordenados por SortOrder</returns>
        public async Task<IEnumerable<ClientStatus>> GetActiveAsync()
        {
            return await _clientStatusRepository.GetActiveAsync();
        }

        /// <summary>
        /// Busca todas as opções de status de cliente ativas para dropdown
        /// </summary>
        /// <returns>Lista de opções de status ativas</returns>
        public async Task<IEnumerable<ClientStatus>> GetActiveClientStatusOptionsAsync()
        {
            return await _clientStatusRepository.GetActiveAsync();
        }
    }
}
