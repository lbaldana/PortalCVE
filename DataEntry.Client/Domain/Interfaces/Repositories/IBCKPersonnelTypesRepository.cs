using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IBCKPersonnelTypesRepository : IRepository<BCKPersonnelTypes>
    {
        /// <summary>
        /// Busca todos os tipos de pessoal do BCK
        /// </summary>
        /// <returns>Lista de tipos de pessoal do BCK</returns>
        Task<IEnumerable<BCKPersonnelTypes>> GetActiveAsync();
    }
}
