using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface para repositório de categorias de cliente privado
    /// </summary>
    public interface IPrivateClientCategoryRepository : IRepository<PrivateClientCategory>
    {
        /// <summary>
        /// Busca todas as categorias de cliente privado ativas
        /// </summary>
        /// <returns>Lista de categorias de cliente privado ativas</returns>
        Task<IEnumerable<PrivateClientCategory>> GetActiveAsync();
    }
} 