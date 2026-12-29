using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.ValueObjects;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IClientResponsiblePersonnelRepository : IRepository<ClientResponsiblePersonnel>
    {
        /// <summary>
        /// Busca todas as pessoas responsáveis ativas
        /// </summary>
        /// <returns>Lista de pessoas responsáveis ativas</returns>
        Task<IEnumerable<ClientResponsiblePersonnel>> GetActiveAsync();

        /// <summary>
        /// Busca pessoas responsáveis por cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas responsáveis pelo cliente</returns>
        Task<IEnumerable<ClientResponsiblePersonnel>> GetByClientAsync(int clientId);

        /// <summary>
        /// Busca pessoas responsáveis por usuário
        /// </summary>
        /// <param name="userId">ID do usuário</param>
        /// <returns>Lista de pessoas responsáveis pelo usuário</returns>
        Task<IEnumerable<ClientResponsiblePersonnel>> GetByUserAsync(int userId);

        /// <summary>
        /// Busca pessoa responsável por cliente e usuário
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="userId">ID do usuário</param>
        /// <returns>Pessoa responsável encontrada ou null</returns>
        Task<ClientResponsiblePersonnel?> GetByClientAndUserAsync(int clientId, int userId);

        /// <summary>
        /// Busca pessoas responsáveis por tipo de responsabilidade
        /// </summary>
        /// <param name="responsibilityTypeId">ID do tipo de responsabilidade</param>
        /// <returns>Lista de pessoas responsáveis do tipo especificado</returns>
        Task<IEnumerable<ClientResponsiblePersonnel>> GetByResponsibilityTypeAsync(int responsibilityTypeId);

        /// <summary>
        /// Busca pessoas responsáveis ativas por cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas responsáveis ativas pelo cliente</returns>
        Task<IEnumerable<ClientResponsiblePersonnel>> GetActiveByClientAsync(int clientId);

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
        /// Retorna o responsável da Central de Cadastro
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas responsáveis com dados expandidos</returns>
        Task<ClientResponsiblePersonnelWithUserDto> GetRegistrationCenterUserAsync(int clientId);
    }
}
