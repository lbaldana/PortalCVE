using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Client.Application.DTOs;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IBCKPersonRepository : IRepository<BCKPerson>
    {
        /// <summary>
        /// Busca todas as pessoas BCK ativas
        /// </summary>
        /// <returns>Lista de pessoas BCK ativas</returns>
        Task<IEnumerable<BCKPerson>> GetActiveAsync();

        /// <summary>
        /// Busca pessoas BCK por cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas BCK do cliente</returns>
        Task<IEnumerable<BCKPerson>> GetByClientAsync(int clientId);

        /// <summary>
        /// Busca pessoa BCK por cliente e pessoa
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="personId">ID da pessoa</param>
        /// <returns>Pessoa BCK encontrada ou null</returns>
        Task<BCKPerson?> GetByClientAndPersonAsync(int clientId, int personId);

        /// <summary>
        /// Busca pessoas BCK por tipo de pessoal
        /// </summary>
        /// <param name="personnelTypeId">ID do tipo de pessoal</param>
        /// <returns>Lista de pessoas BCK do tipo especificado</returns>
        Task<IEnumerable<BCKPerson>> GetByPersonnelTypeAsync(int personnelTypeId);

        /// <summary>
        /// Busca pessoas BCK por cliente incluindo todos os relacionamentos necessários
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas BCK do cliente com relacionamentos</returns>
        Task<IEnumerable<BCKPerson>> GetByClientWithRelationsAsync(int clientId);

        /// <summary>
        /// Busca pessoas BCK por cliente com tipos de contato já mapeados
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de executivos com dados completos incluindo tipos de contato</returns>
        Task<IEnumerable<ExecutivesStepDataDto>> GetByClientWithContactTypesAsync(int clientId);
    }
}