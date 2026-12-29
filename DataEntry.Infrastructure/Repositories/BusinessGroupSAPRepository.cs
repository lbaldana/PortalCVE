using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class BusinessGroupSAPRepository(DataEntryDbContext context) : GenericRepository<BusinessGroupSAP>(context), IBusinessGroupSAPRepository
    {
        public async Task<IEnumerable<BusinessGroupSAP>> SearchGroupsAsync(
            int? grupoEmprCod = null,
            string? groupName = null)
        {

            var baseQuery = _context.Set<BusinessGroupSAP>().AsQueryable();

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
                    .Where(c => EF.Functions.Like(c.Grupo, $"%{groupName}%"))
                    .ToListAsync();

            // Ambos informados → faz UNION (junção sem duplicar registros)
            if (hasCode && hasName)
            {
                var queryByCode = baseQuery.Where(c => c.YcsGrupoEmprCod == grupoEmprCod.Value);
                var queryByName = baseQuery.Where(c => EF.Functions.Like(c.Grupo, $"%{groupName}%"));

                var combined = queryByCode.Union(queryByName);

                if (combined != null && combined.Any())
                {
                    return await combined.ToListAsync();
                }
            }

            // Nenhum filtro informado → retorna todos
            return await baseQuery.ToListAsync();
        }

        public async Task<BusinessGroupSAP?> GetByIdAsync(int id) =>
            await _context.Set<BusinessGroupSAP>().FindAsync(id);

        public async Task<IEnumerable<BusinessGroupSAP>> GetAllAsync() =>
            await _context.Set<BusinessGroupSAP>().ToListAsync();

        public async Task AddAsync(BusinessGroupSAP entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            entity.Id = 0; 

            await _context.Set<BusinessGroupSAP>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(BusinessGroupSAP entity)
        {
            _context.Set<BusinessGroupSAP>().Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _context.Set<BusinessGroupSAP>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}