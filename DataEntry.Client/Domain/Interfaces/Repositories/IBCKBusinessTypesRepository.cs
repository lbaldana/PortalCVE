using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IBCKBusinessTypesRepository : IRepository<BCKBusinessTypes>
    {
        /// <summary>
        /// Busca todos os tipos de Business do BCK
        /// </summary>
        /// <returns>Lista de tipos de BCK</returns>
        Task<IEnumerable<BCKBusinessTypes>> GetAsync();

        /// <summary>
        /// Busca tipo de Business do BCK por código
        /// </summary>
        /// <param name="code">Código do tipo de Business do BCK</param>
        /// <returns>Tipo de Business do BCK encontrado ou null</returns>
        Task<BCKBusinessTypes?> GetByCodeAsync(int code);

        /// <summary>
        /// Busca tipo de Business do BCK por nome
        /// </summary>
        /// <param name="name">Nome do tipo de Business do BCK</param>
        /// <returns>Tipo de Business do BCK encontrado ou null</returns>
        Task<BCKBusinessTypes?> GetByBusinessAsync(string business);
    }
}
