using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Client.Domain.Services
{
    public class ContactDomainService(
        IClientContactsRepository clientContactsRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<ClientContacts>(clientContactsRepository, unitOfWork), IContactDomainService
    {
        private readonly IClientContactsRepository _clientContactsRepository = clientContactsRepository ?? throw new ArgumentNullException(nameof(clientContactsRepository));

        public async Task<ClientContacts> AddContactAsync(ClientContacts contact)
        {
            //// Validar se o contato já existe
            //var exists = await ContactExistsAsync(contact.ClientID, contact.ContactValue, contact.ContactsTypeID);
            //if (exists)
            //{
            //    throw new InvalidOperationException($"Contato já existe para este cliente");
            //}

            // Adicionar o contato
            await AddAsync(contact);

            return contact;
        }

        public async Task<IEnumerable<ClientContacts>> GetContactsByClientAsync(int clientId)
        {
            // Buscar contatos do cliente
            return await _clientContactsRepository.GetByClientAsync(clientId);
        }

        public async Task<ClientContacts> UpdateContactAsync(ClientContacts contact)
        {
            // Atualizar o contato
            await UpdateAsync(contact);

            return contact;
        }

        public async Task<bool> RemoveContactAsync(int contactId)
        {
            // Buscar o contato
            var contact = await _clientContactsRepository.GetByIdAsync(contactId);
            if (contact == null)
            {
                return false;
            }

            // Remover o contato
            await _clientContactsRepository.DeleteAsync(contactId);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ContactExistsAsync(int clientId, string contactValue, int contactTypeId)
        {
            // Verificar se o contato já existe
            var existingContact = await _clientContactsRepository.GetByClientAndValueAndTypeAsync(clientId, contactValue, contactTypeId);
            return existingContact != null;
        }
    }
}
