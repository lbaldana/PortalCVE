using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface ILocalizationRepository : IRepository<Localization>
    {
        /// <summary>
        /// Busca todas as localizações ativas
        /// </summary>
        /// <returns>Lista de localizações ativas</returns>
        Task<IEnumerable<Localization>> GetActiveLocalizationsAsync();

        /// <summary>
        /// Busca localização por código ISO
        /// </summary>
        /// <param name="isoCode">Código ISO do país</param>
        /// <returns>Localização ou null se não encontrada</returns>
        Task<Localization?> GetByIsoCodeAsync(string isoCode);

        /// <summary>
        /// Busca localizações por região
        /// </summary>
        /// <param name="regionCode">Código da região</param>
        /// <returns>Lista de localizações da região</returns>
        Task<IEnumerable<Localization>> GetByRegionAsync(string regionCode);

        /// <summary>
        /// Busca todas as regiões disponíveis
        /// </summary>
        /// <returns>Lista de códigos de região únicos</returns>
        Task<IEnumerable<string>> GetAvailableRegionsAsync();

        /// <summary>
        /// Busca localizações por termo de pesquisa (nome ou código ISO)
        /// </summary>
        /// <param name="searchTerm">Termo para pesquisar</param>
        /// <returns>Lista de localizações que correspondem ao termo</returns>
        Task<IEnumerable<Localization>> SearchByTermAsync(string searchTerm);

        /// <summary>
        /// Verifica se existe uma localização com o código ISO especificado
        /// </summary>
        /// <param name="isoCode">Código ISO para verificar</param>
        /// <param name="excludeId">ID para excluir da verificação (útil para updates)</param>
        /// <returns>True se o código já existe</returns>
        Task<bool> ExistsByIsoCodeAsync(string isoCode, int? excludeId = null);

        /// <summary>
        /// Busca localizações agrupadas por região
        /// </summary>
        /// <returns>Dicionário com região como chave e lista de localizações como valor</returns>
        Task<Dictionary<string, List<Localization>>> GetLocalizationsGroupedByRegionAsync();
    }
} 