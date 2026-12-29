using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Infrastructure.Repositories
{
    public class EconomicGroupRepository(DataEntryDbContext context) : GenericRepository<EconomicGroup>(context), IEconomicGroupRepository
    {
        public async Task<IEnumerable<EconomicGroup>> SearchGroupsAsync(
            int? grupoEmprCod = null,
            string? groupName = null)
        {
        
                var baseQuery = _context.Set<EconomicGroup>().AsQueryable();

                bool hasCode = grupoEmprCod.HasValue && grupoEmprCod != 0;
                bool hasName = !string.IsNullOrWhiteSpace(groupName);

                // Apenas código informado
                if (hasCode && !hasName)
                    return await baseQuery
                        .Where(c => c.YcsGrupoEmprCod == grupoEmprCod.Value)
                        .ToListAsync();

                // Apenas nome informado
                if (!hasCode && hasName)
                    return await baseQuery
                        .Where(c => EF.Functions.Like(c.GenDesc, $"%{groupName}%"))
                        .ToListAsync();

                // Ambos informados → faz UNION (junção sem duplicar registros)
                if (hasCode && hasName)
                {
                    var queryByCode = baseQuery.Where(c => c.YcsGrupoEmprCod == grupoEmprCod.Value);
                    var queryByName = baseQuery.Where(c => EF.Functions.Like(c.GenDesc, $"%{groupName}%"));

                    var combined = queryByCode.Union(queryByName);

                    if (combined != null && combined.Any())
                    {
                        return await combined.ToListAsync();
                    }
                }

                // Nenhum filtro informado → retorna todos
                return await baseQuery.ToListAsync();
        }


        public async Task<EconomicGroup?> GetByIdAsync(int id) =>
            await _context.Set<EconomicGroup>().FindAsync(id);

        public async Task<IEnumerable<EconomicGroup>> GetAllAsync() =>
            await _context.Set<EconomicGroup>().ToListAsync();

        public async Task AddAsync(EconomicGroup entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            entity.Id = 0;

            await _context.Set<EconomicGroup>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(EconomicGroup entity)
        {
            _context.Set<EconomicGroup>().Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _context.Set<EconomicGroup>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}
