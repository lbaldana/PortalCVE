using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IBCKTypesRepository : IRepository<BCKTypes>
    {
        /// <summary>
        /// Busca todos os tipos de BCK ativos
        /// </summary>
        /// <returns>Lista de tipos de BCK ativos</returns>
        Task<IEnumerable<BCKTypes>> GetActiveAsync();

        /// <summary>
        /// Busca tipo de BCK por código
        /// </summary>
        /// <param name="code">Código do tipo de BCK</param>
        /// <returns>Tipo de BCK encontrado ou null</returns>
        Task<BCKTypes?> GetByCodeAsync(string code);

        /// <summary>
        /// Busca tipo de BCK por nome
        /// </summary>
        /// <param name="name">Nome do tipo de BCK</param>
        /// <returns>Tipo de BCK encontrado ou null</returns>
        Task<BCKTypes?> GetByNameAsync(string name);
    }
}
