using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface do repositório de contatos de pessoas
    /// </summary>
    public interface IPersonContactRepository : IRepository<PersonContacts>
    {
        /// <summary>
        /// Busca contatos por pessoa
        /// </summary>
        /// <param name="personId">ID da pessoa</param>
        /// <returns>Lista de contatos da pessoa</returns>
        Task<IEnumerable<PersonContacts>> GetByPersonIdAsync(int personId);

        /// <summary>
        /// Busca contatos ativos por pessoa
        /// </summary>
        /// <param name="personId">ID da pessoa</param>
        /// <returns>Lista de contatos ativos da pessoa</returns>
        Task<IEnumerable<PersonContacts>> GetActiveByPersonIdAsync(int personId);

        /// <summary>
        /// Busca contatos ativos por pessoa com informações dos tipos de contato
        /// </summary>
        /// <param name="personId">ID da pessoa</param>
        /// <returns>Lista de contatos ativos da pessoa com tipos de contato</returns>
        Task<IEnumerable<PersonContactWithTypeDto>> GetActiveByPersonIdWithContactTypesAsync(int personId);

        /// <summary>
        /// Busca contato por pessoa, valor e tipo
        /// </summary>
        /// <param name="personId">ID da pessoa</param>
        /// <param name="contactValue">Valor do contato</param>
        /// <param name="contactTypeId">ID do tipo de contato</param>
        /// <returns>Contato encontrado ou null</returns>
        Task<PersonContacts?> GetByPersonAndValueAndTypeAsync(int personId, string contactValue, int contactTypeId);

        /// <summary>
        /// Busca contatos por tipo de contato
        /// </summary>
        /// <param name="contactTypeId">ID do tipo de contato</param>
        /// <returns>Lista de contatos do tipo especificado</returns>
        Task<IEnumerable<PersonContacts>> GetByContactTypeAsync(int contactTypeId);
    }
}
