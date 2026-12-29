using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    /// <summary>
    /// Implementação do repositório de programas de cliente
    /// </summary>
    public class ClientProgramRepository(DataEntryDbContext context) : GenericRepository<ClientProgram>(context), IClientProgramRepository
    {
        /// <summary>
        /// Busca todos os programas de cliente ativos
        /// </summary>
        /// <returns>Lista de programas de cliente ativos</returns>
        public async Task<IEnumerable<ClientProgram>> GetActiveAsync()
        {
            return await _context.Set<ClientProgram>()
                .Where(cp => cp.IsActive)
                .OrderBy(cp => cp.Name)
                .ToListAsync();
        }
    }
} 