using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    /// <summary>
    /// Domain Service para operações de contatos do cliente
    /// </summary>
    public interface IContactDomainService : IGenericDomainService<ClientContacts>
    {
        /// <summary>
        /// Adiciona um contato ao cliente
        /// </summary>
        /// <param name="contact">Dados do contato</param>
        /// <returns>Contato criado</returns>
        Task<ClientContacts> AddContactAsync(ClientContacts contact);

        /// <summary>
        /// Busca contatos de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de contatos</returns>
        Task<IEnumerable<ClientContacts>> GetContactsByClientAsync(int clientId);

        /// <summary>
        /// Atualiza um contato existente
        /// </summary>
        /// <param name="contact">Dados do contato atualizado</param>
        /// <returns>Contato atualizado</returns>
        Task<ClientContacts> UpdateContactAsync(ClientContacts contact);

        /// <summary>
        /// Remove um contato
        /// </summary>
        /// <param name="contactId">ID do contato</param>
        /// <returns>True se removido com sucesso</returns>
        Task<bool> RemoveContactAsync(int contactId);

        /// <summary>
        /// Valida se o contato já existe para o cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="contactValue">Valor do contato</param>
        /// <param name="contactTypeId">ID do tipo de contato</param>
        /// <returns>True se já existe</returns>
        Task<bool> ContactExistsAsync(int clientId, string contactValue, int contactTypeId);
    }
}
