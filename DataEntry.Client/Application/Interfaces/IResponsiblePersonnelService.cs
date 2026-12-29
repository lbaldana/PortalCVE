using DataEntry.Client.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Application.Interfaces
{
    /// <summary>
    /// Application Service para operações de pessoal responsável pelo cliente
    /// </summary>
    public interface IResponsiblePersonnelService : IGenericApplicationService<ClientResponsiblePersonnelDto>
    {
        /// <summary>
        /// Adiciona uma pessoa responsável ao cliente
        /// </summary>
        /// <param name="createDto">Dados para criar a pessoa responsável</param>
        /// <returns>Pessoa responsável criada</returns>
        Task<ClientResponsiblePersonnelDto> AddResponsiblePersonnelAsync(CreateClientResponsiblePersonnelDto createDto);

        /// <summary>
        /// Busca pessoas responsáveis por cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Lista de pessoas responsáveis</returns>
        Task<IEnumerable<ClientResponsiblePersonnelDto>> GetByClientAsync(int clientId);

        /// <summary>
        /// Remove uma pessoa responsável
        /// </summary>
        /// <param name="responsiblePersonnelId">ID da pessoa responsável</param>
        /// <returns>True se removido com sucesso</returns>
        Task<bool> RemoveResponsiblePersonnelAsync(int responsiblePersonnelId);
    }
}
