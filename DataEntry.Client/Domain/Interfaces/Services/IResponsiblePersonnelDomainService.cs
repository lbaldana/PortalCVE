using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.ValueObjects;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    /// <summary>
    /// Domain Service para operações de pessoal responsável pelo cliente
    /// </summary>
    public interface IResponsiblePersonnelDomainService : IGenericDomainService<ClientResponsiblePersonnel>
    {
        /// <summary>
        /// Adiciona uma pessoa responsável ao cliente
        /// </summary>
        /// <param name="responsiblePerson">Dados da pessoa responsável</param>
        /// <returns>Pessoa responsável criada</returns>
        Task<ClientResponsiblePersonnel> AddResponsiblePersonnelAsync(ClientResponsiblePersonnel responsiblePerson);

        /// <summary>
        /// Busca pessoas responsáveis por cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas responsáveis</returns>
        Task<IEnumerable<ClientResponsiblePersonnel>> GetByClientAsync(int clientId);

        /// <summary>
        /// Busca pessoas responsáveis por usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <returns>Lista de pessoas responsáveis</returns>
        Task<IEnumerable<ClientResponsiblePersonnel>> GetByUserAsync(int userId);

        /// <summary>
        /// Atualiza uma pessoa responsável existente
        /// </summary>
        /// <param name="responsiblePerson">Dados da pessoa responsável atualizada</param>
        /// <returns>Pessoa responsável atualizada</returns>
        Task<ClientResponsiblePersonnel> UpdateResponsiblePersonnelAsync(ClientResponsiblePersonnel responsiblePerson);

        /// <summary>
        /// Remove uma pessoa responsável
        /// </summary>
        /// <param name="responsiblePersonnelId">ID da pessoa responsável</param>
        /// <returns>True se removido com sucesso, false caso contrário</returns>
        Task<bool> RemoveResponsiblePersonnelAsync(int responsiblePersonnelId);

        /// <summary>
        /// Adiciona um contato para uma pessoa responsável
        /// </summary>
        /// <param name="contact">Dados do contato</param>
        /// <returns>Contato criado</returns>
        Task<ClientResponsiblePersonnelContacts> AddContactAsync(ClientResponsiblePersonnelContacts contact);

        /// <summary>
        /// Atualiza um contato de uma pessoa responsável
        /// </summary>
        /// <param name="contact">Dados do contato atualizado</param>
        /// <returns>Contato atualizado</returns>
        Task<ClientResponsiblePersonnelContacts> UpdateContactAsync(ClientResponsiblePersonnelContacts contact);

        /// <summary>
        /// Remove um contato de uma pessoa responsável
        /// </summary>
        /// <param name="contactId">ID do contato</param>
        /// <returns>True se removido com sucesso, false caso contrário</returns>
        Task<bool> RemoveContactAsync(int contactId);

        /// <summary>
        /// Verifica se um contato já existe
        /// </summary>
        /// <param name="responsiblePersonnelId">ID da pessoa responsável</param>
        /// <param name="contactValue">Valor do contato</param>
        /// <param name="contactTypeId">ID do tipo de contato</param>
        /// <returns>True se o contato existe, false caso contrário</returns>
        Task<bool> ContactExistsAsync(int responsiblePersonnelId, string contactValue, int contactTypeId);

        /// <summary>
        /// Busca pessoas responsáveis por cliente com informações completas do usuário e tipo de responsabilidade
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas responsáveis com dados expandidos</returns>
        Task<IEnumerable<ClientResponsiblePersonnelWithUserDto>> GetByClientWithUserInfoAsync(int clientId);

        /// <summary>
        /// Busca todos os tipos de responsabilidade ativos
        /// </summary>
        /// <returns>Lista de tipos de responsabilidade ativos</returns>
        Task<IEnumerable<ResponsibilityTypeDto>> GetActiveResponsibilityTypesAsync();

        /// <summary>
        /// Busca usuários ativos para dropdown
        /// </summary>
        /// <returns>Lista de usuários ativos</returns>
        Task<IEnumerable<ActiveUserDto>> GetActiveUsersAsync();

        /// <summary>
        /// Responsável da Central de Cadastro pelo Cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas responsáveis com dados expandidos</returns>
        Task<ClientResponsiblePersonnelWithUserDto> GetRegistrationCenterUserAsync(int clientId);
    }
}
