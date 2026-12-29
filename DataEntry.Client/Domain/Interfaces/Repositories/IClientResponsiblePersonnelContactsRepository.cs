using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IClientResponsiblePersonnelContactsRepository : IRepository<ClientResponsiblePersonnelContacts>
    {
        /// <summary>
        /// Busca todos os contatos de pessoal responsável ativos
        /// </summary>
        /// <returns>Lista de contatos ativos</returns>
        Task<IEnumerable<ClientResponsiblePersonnelContacts>> GetActiveAsync();

        /// <summary>
        /// Busca contatos por pessoa responsável
        /// </summary>
        /// <param name="responsiblePersonnelId">ID da pessoa responsável</param>
        /// <returns>Lista de contatos da pessoa responsável</returns>
        Task<IEnumerable<ClientResponsiblePersonnelContacts>> GetByResponsiblePersonnelAsync(int responsiblePersonnelId);

        /// <summary>
        /// Busca contato por pessoa responsável, valor e tipo
        /// </summary>
        /// <param name="responsiblePersonnelId">ID da pessoa responsável</param>
        /// <param name="contactValue">Valor do contato</param>
        /// <param name="contactTypeId">ID do tipo de contato</param>
        /// <returns>Contato encontrado ou null</returns>
        Task<ClientResponsiblePersonnelContacts?> GetByResponsiblePersonnelAndValueAndTypeAsync(int responsiblePersonnelId, string contactValue, int contactTypeId);

        /// <summary>
        /// Busca contatos por tipo de contato
        /// </summary>
        /// <param name="contactTypeId">ID do tipo de contato</param>
        /// <returns>Lista de contatos do tipo especificado</returns>
        Task<IEnumerable<ClientResponsiblePersonnelContacts>> GetByContactTypeAsync(int contactTypeId);

        /// <summary>
        /// Busca contatos ativos por pessoa responsável
        /// </summary>
        /// <param name="responsiblePersonnelId">ID da pessoa responsável</param>
        /// <returns>Lista de contatos ativos da pessoa responsável</returns>
        Task<IEnumerable<ClientResponsiblePersonnelContacts>> GetActiveByResponsiblePersonnelAsync(int responsiblePersonnelId);
    }
}
