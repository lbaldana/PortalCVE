using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IClientContactsRepository : IRepository<ClientContacts>
    {
        /// <summary>
        /// Busca todos os contatos de cliente ativos
        /// </summary>
        /// <returns>Lista de contatos ativos</returns>
        Task<IEnumerable<ClientContacts>> GetActiveAsync();

        /// <summary>
        /// Busca contatos por cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de contatos do cliente</returns>
        Task<IEnumerable<ClientContacts>> GetByClientAsync(int clientId);

        /// <summary>
        /// Busca contato por cliente, valor e tipo
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="contactValue">Valor do contato</param>
        /// <param name="contactTypeId">ID do tipo de contato</param>
        /// <returns>Contato encontrado ou null</returns>
        Task<ClientContacts?> GetByClientAndValueAndTypeAsync(int clientId, string contactValue, int contactTypeId);

        /// <summary>
        /// Busca contatos por tipo de contato
        /// </summary>
        /// <param name="contactTypeId">ID do tipo de contato</param>
        /// <returns>Lista de contatos do tipo especificado</returns>
        Task<IEnumerable<ClientContacts>> GetByContactTypeAsync(int contactTypeId);

        /// <summary>
        /// Busca contatos ativos por cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de contatos ativos do cliente</returns>
        Task<IEnumerable<ClientContacts>> GetActiveByClientAsync(int clientId);
    }
}
