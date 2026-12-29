using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    /// <summary>
    /// Domain Service para operações de opções de dropdown e listas de referência
    /// </summary>
    public interface IOptionsDomainService
    {
        /// <summary>
        /// Busca todas as opções de localização ativas
        /// </summary>
        /// <returns>Lista de localizações ativas</returns>
        Task<IEnumerable<Localization>> GetActiveLocalizationsAsync();

        /// <summary>
        /// Busca opções de tipos de organização para dropdown
        /// </summary>
        /// <returns>Lista de tipos de organização ativos</returns>
        Task<IEnumerable<OrganizationType>> GetActiveOrganizationTypesAsync();

        /// <summary>
        /// Busca opções de categorias para dropdown
        /// </summary>
        /// <returns>Lista de categorias ativas</returns>
        Task<IEnumerable<Category>> GetActiveCategoriesAsync();

        /// <summary>
        /// Busca opções de programas de cliente para dropdown
        /// </summary>
        /// <returns>Lista de programas de cliente ativos</returns>
        Task<IEnumerable<ClientProgram>> GetActiveClientProgramsAsync();

        /// <summary>
        /// Busca opções de categorias de cliente privado para dropdown
        /// </summary>
        /// <returns>Lista de categorias de cliente privado ativas</returns>
        Task<IEnumerable<PrivateClientCategory>> GetActivePrivateClientCategoriesAsync();

        /// <summary>
        /// Busca opções de tipos de pessoa para dropdown
        /// </summary>
        /// <returns>Lista de tipos de pessoa ativos</returns>
        Task<IEnumerable<BCKPersonnelTypes>> GetActiveBCKPersonnelTypesAsync();

        /// <summary>
        /// Busca opções de tipos de BCK para dropdown
        /// </summary>
        /// <returns>Lista de tipos de BCK ativos</returns>
        Task<IEnumerable<BCKTypes>> GetActiveBCKTypesAsync();

        /// <summary>
        /// Busca opções de status de cliente para dropdown
        /// </summary>
        /// <returns>Lista de status de cliente ativos</returns>
        Task<IEnumerable<ClientStatus>> GetActiveClientStatusesAsync();

        /// <summary>
        /// Busca opções de tipos de Business de BCK para dropdown
        /// </summary>
        /// <returns>Lista de tipos de Business de BCK</returns>
        Task<IEnumerable<BCKBusinessTypes>> GetBCKBusinessTypesAsync();
    }
}
