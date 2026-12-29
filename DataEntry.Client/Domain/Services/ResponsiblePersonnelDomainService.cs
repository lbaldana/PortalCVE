using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.ValueObjects;

namespace DataEntry.Client.Domain.Services
{
    public class ResponsiblePersonnelDomainService(
        IClientResponsiblePersonnelRepository clientResponsiblePersonnelRepository,
        IClientResponsiblePersonnelContactsRepository clientResponsiblePersonnelContactsRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<ClientResponsiblePersonnel>(clientResponsiblePersonnelRepository, unitOfWork), IResponsiblePersonnelDomainService
    {
        private readonly IClientResponsiblePersonnelRepository _clientResponsiblePersonnelRepository = clientResponsiblePersonnelRepository ?? throw new ArgumentNullException(nameof(clientResponsiblePersonnelRepository));
        private readonly IClientResponsiblePersonnelContactsRepository _clientResponsiblePersonnelContactsRepository = clientResponsiblePersonnelContactsRepository ?? throw new ArgumentNullException(nameof(clientResponsiblePersonnelContactsRepository));

        public async Task<ClientResponsiblePersonnel> AddResponsiblePersonnelAsync(ClientResponsiblePersonnel responsiblePerson)
        {
            // Validar se a pessoa responsável já existe para este cliente e usuário
            var existingPerson = await _clientResponsiblePersonnelRepository.GetByClientAndUserAsync(responsiblePerson.ClientID, responsiblePerson.UserID);
            if (existingPerson != null)
            {
                throw new InvalidOperationException($"Pessoa responsável já existe para este cliente e usuário");
            }

            // Adicionar a pessoa responsável
            await AddAsync(responsiblePerson);

            return responsiblePerson;
        }

        public async Task<IEnumerable<ClientResponsiblePersonnel>> GetByClientAsync(int clientId)
        {
            // Buscar pessoas responsáveis pelo cliente
            return await _clientResponsiblePersonnelRepository.GetByClientAsync(clientId);
        }

        public async Task<IEnumerable<ClientResponsiblePersonnel>> GetByUserAsync(int userId)
        {
            // Buscar pessoas responsáveis pelo usuário
            return await _clientResponsiblePersonnelRepository.GetByUserAsync(userId);
        }

        public async Task<ClientResponsiblePersonnel> UpdateResponsiblePersonnelAsync(ClientResponsiblePersonnel responsiblePerson)
        {
            // Atualizar a pessoa responsável
            await UpdateAsync(responsiblePerson);

            return responsiblePerson;
        }

        public async Task<bool> RemoveResponsiblePersonnelAsync(int responsiblePersonnelId)
        {
            // Buscar a pessoa responsável
            var responsiblePerson = await _clientResponsiblePersonnelRepository.GetByIdAsync(responsiblePersonnelId);
            if (responsiblePerson == null)
            {
                return false;
            }

            // Remover a pessoa responsável
            await _clientResponsiblePersonnelRepository.DeleteAsync(responsiblePersonnelId);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<ClientResponsiblePersonnelContacts> AddContactAsync(ClientResponsiblePersonnelContacts contact)
        {
            // Validar se o contato já existe
            var exists = await ContactExistsAsync(contact.ClientResponsiblePersonnelID, contact.ContactValue, contact.ContactsTypeID);
            if (exists)
            {
                throw new InvalidOperationException($"Contato já existe para esta pessoa responsável");
            }

            // Adicionar o contato
            await _clientResponsiblePersonnelContactsRepository.AddAsync(contact);
            await _unitOfWork.SaveChangesAsync();

            return contact;
        }

        public async Task<ClientResponsiblePersonnelContacts> UpdateContactAsync(ClientResponsiblePersonnelContacts contact)
        {
            // Atualizar o contato
            await _clientResponsiblePersonnelContactsRepository.UpdateAsync(contact);
            await _unitOfWork.SaveChangesAsync();

            return contact;
        }

        public async Task<bool> RemoveContactAsync(int contactId)
        {
            // Buscar o contato
            var contact = await _clientResponsiblePersonnelContactsRepository.GetByIdAsync(contactId);
            if (contact == null)
            {
                return false;
            }

            // Remover o contato
            await _clientResponsiblePersonnelContactsRepository.DeleteAsync(contactId);
            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ContactExistsAsync(int responsiblePersonnelId, string contactValue, int contactTypeId)
        {
            var contact = await _clientResponsiblePersonnelContactsRepository.GetByResponsiblePersonnelAndValueAndTypeAsync(responsiblePersonnelId, contactValue, contactTypeId);
            return contact != null;
        }

        public async Task<IEnumerable<ClientResponsiblePersonnelWithUserDto>> GetByClientWithUserInfoAsync(int clientId)
        {
            // Buscar pessoas responsáveis com informações completas do usuário
            return await _clientResponsiblePersonnelRepository.GetByClientWithUserInfoAsync(clientId);
        }

        public async Task<IEnumerable<ResponsibilityTypeDto>> GetActiveResponsibilityTypesAsync()
        {
            // Buscar tipos de responsabilidade ativos
            return await _clientResponsiblePersonnelRepository.GetActiveResponsibilityTypesAsync();
        }

        public async Task<IEnumerable<ActiveUserDto>> GetActiveUsersAsync()
        {
            // Buscar usuários ativos
            return await _clientResponsiblePersonnelRepository.GetActiveUsersAsync();
        }

        public async Task<ClientResponsiblePersonnelWithUserDto> GetRegistrationCenterUserAsync(int clientId)
        {
            // Buscar responsável da Central de Cadastro pelo usuário
            return await _clientResponsiblePersonnelRepository.GetRegistrationCenterUserAsync(clientId);
        }
    }
}
