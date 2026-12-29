using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class LocalizationRepository(DataEntryDbContext context) : GenericRepository<Localization>(context), ILocalizationRepository
    {
        /// <summary>
        /// Busca todas as localizações ativas
        /// </summary>
        /// <returns>Lista de localizações ativas</returns>
        public async Task<IEnumerable<Localization>> GetActiveLocalizationsAsync()
        {
            return await _context.Set<Localization>()
                .Where(l => l.IsActive)
                .OrderBy(l => l.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Busca localização por código ISO
        /// </summary>
        /// <param name="isoCode">Código ISO do país</param>
        /// <returns>Localização ou null se não encontrada</returns>
        public async Task<Localization?> GetByIsoCodeAsync(string isoCode)
        {
            return await _context.Set<Localization>()
                .FirstOrDefaultAsync(l => l.IsoCode == isoCode && l.IsActive);
        }

        /// <summary>
        /// Busca localizações por região
        /// </summary>
        /// <param name="regionCode">Código da região</param>
        /// <returns>Lista de localizações da região</returns>
        public async Task<IEnumerable<Localization>> GetByRegionAsync(string regionCode)
        {
            return await _context.Set<Localization>()
                .Where(l => l.RegionCode == regionCode && l.IsActive)
                .OrderBy(l => l.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Busca todas as regiões disponíveis
        /// </summary>
        /// <returns>Lista de códigos de região únicos</returns>
        public async Task<IEnumerable<string>> GetAvailableRegionsAsync()
        {
            return await _context.Set<Localization>()
                .Where(l => l.IsActive && !string.IsNullOrEmpty(l.RegionCode))
                .Select(l => l.RegionCode!)
                .Distinct()
                .OrderBy(r => r)
                .ToListAsync();
        }

        /// <summary>
        /// Busca localizações por termo de pesquisa (nome ou código ISO)
        /// </summary>
        /// <param name="searchTerm">Termo para pesquisar</param>
        /// <returns>Lista de localizações que correspondem ao termo</returns>
        public async Task<IEnumerable<Localization>> SearchByTermAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetActiveLocalizationsAsync();

            searchTerm = searchTerm.ToLower();

            return await _context.Set<Localization>()
                .Where(l => l.IsActive && 
                           (EF.Functions.Like(l.Name.ToLower(), $"%{searchTerm}%") ||
                            EF.Functions.Like(l.IsoCode!.ToLower(), $"%{searchTerm}%")))
                .OrderBy(l => l.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Verifica se existe uma localização com o código ISO especificado
        /// </summary>
        /// <param name="isoCode">Código ISO para verificar</param>
        /// <param name="excludeId">ID para excluir da verificação (útil para updates)</param>
        /// <returns>True se o código já existe</returns>
        public async Task<bool> ExistsByIsoCodeAsync(string isoCode, int? excludeId = null)
        {
            var query = _context.Set<Localization>()
                .Where(l => l.IsoCode == isoCode);

            if (excludeId.HasValue)
                query = query.Where(l => l.LocalizationID != excludeId.Value);

            return await query.AnyAsync();
        }

        /// <summary>
        /// Busca localizações agrupadas por região
        /// </summary>
        /// <returns>Dicionário com região como chave e lista de localizações como valor</returns>
        public async Task<Dictionary<string, List<Localization>>> GetLocalizationsGroupedByRegionAsync()
        {
            var localizations = await _context.Set<Localization>()
                .Where(l => l.IsActive)
                .OrderBy(l => l.RegionCode)
                .ThenBy(l => l.Name)
                .ToListAsync();

            return localizations
                .GroupBy(l => l.RegionCode ?? "OTHER")
                .ToDictionary(
                    g => g.Key,
                    g => g.ToList()
                );
        }
    }
} 