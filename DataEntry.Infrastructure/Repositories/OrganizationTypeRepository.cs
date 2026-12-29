using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class OrganizationTypeRepository(DataEntryDbContext context) : GenericRepository<OrganizationType>(context), IOrganizationTypeRepository
    {
        /// <summary>
        /// Busca todos os tipos de organização ativos
        /// </summary>
        /// <returns>Lista de tipos de organização ativos</returns>
        public async Task<IEnumerable<OrganizationType>> GetActiveOrganizationTypesAsync()
        {
            return await _context.Set<OrganizationType>()
                .Where(o => o.IsActive)
                .OrderBy(o => o.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Busca tipo de organização por código
        /// </summary>
        /// <param name="code">Código do tipo de organização</param>
        /// <returns>Tipo de organização ou null se não encontrado</returns>
        public async Task<OrganizationType?> GetByCodeAsync(string code)
        {
            return await _context.Set<OrganizationType>()
                .FirstOrDefaultAsync(o => o.Code == code && o.IsActive);
        }

        /// <summary>
        /// Busca tipos de organização por termo de pesquisa (nome ou código)
        /// </summary>
        /// <param name="searchTerm">Termo para pesquisar</param>
        /// <returns>Lista de tipos que correspondem ao termo</returns>
        public async Task<IEnumerable<OrganizationType>> SearchByTermAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetActiveOrganizationTypesAsync();

            searchTerm = searchTerm.ToLower();

            return await _context.Set<OrganizationType>()
                .Where(o => o.IsActive && 
                           (EF.Functions.Like(o.Name.ToLower(), $"%{searchTerm}%") ||
                            EF.Functions.Like(o.Code!.ToLower(), $"%{searchTerm}%") ||
                            EF.Functions.Like(o.Description!.ToLower(), $"%{searchTerm}%")))
                .OrderBy(o => o.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Verifica se existe um tipo de organização com o código especificado
        /// </summary>
        /// <param name="code">Código para verificar</param>
        /// <param name="excludeId">ID para excluir da verificação (útil para updates)</param>
        /// <returns>True se o código já existe</returns>
        public async Task<bool> ExistsByCodeAsync(string code, int? excludeId = null)
        {
            var query = _context.Set<OrganizationType>()
                .Where(o => o.Code == code);

            if (excludeId.HasValue)
                query = query.Where(o => o.OrganizationTypeID != excludeId.Value);

            return await query.AnyAsync();
        }
    }
} 