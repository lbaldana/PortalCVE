using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    /// <summary>
    /// Implementação do repositório de categorias de cliente privado
    /// </summary>
    public class PrivateClientCategoryRepository(DataEntryDbContext context) : GenericRepository<PrivateClientCategory>(context), IPrivateClientCategoryRepository
    {
        /// <summary>
        /// Busca todas as categorias de cliente privado ativas
        /// </summary>
        /// <returns>Lista de categorias de cliente privado ativas</returns>
        public async Task<IEnumerable<PrivateClientCategory>> GetActiveAsync()
        {
            return await _context.Set<PrivateClientCategory>()
                .Where(pcc => pcc.IsActive)
                .OrderBy(pcc => pcc.Name)
                .ToListAsync();
        }
    }
} 