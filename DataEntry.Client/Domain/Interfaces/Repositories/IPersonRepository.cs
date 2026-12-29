using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface do repositório de pessoas
    /// </summary>
    public interface IPersonRepository : IRepository<Person>
    {
        /// <summary>
        /// Busca pessoas por documento
        /// </summary>
        /// <param name="documentNumber">Número do documento</param>
        /// <returns>Pessoa encontrada ou null</returns>
        Task<Person?> GetByDocumentNumberAsync(string documentNumber);

        /// <summary>
        /// Busca pessoas por nome
        /// </summary>
        /// <param name="firstName">Primeiro nome</param>
        /// <param name="lastName">Sobrenome</param>
        /// <returns>Lista de pessoas encontradas</returns>
        Task<IEnumerable<Person>> GetByNameAsync(string firstName, string lastName);

        /// <summary>
        /// Busca pessoas com paginação
        /// </summary>
        /// <param name="searchTerm">Termo de busca</param>
        /// <param name="page">Página</param>
        /// <param name="pageSize">Tamanho da página</param>
        /// <returns>Lista de pessoas e total</returns>
        Task<(IEnumerable<Person> People, int TotalCount)> SearchPeopleAsync(
            string? searchTerm = null,
            int page = 1,
            int pageSize = 50);
    }
} 