using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    /// <summary>
    /// Implementação do repositório para operações de status de cliente
    /// </summary>
    public class ClientStatusRepository(DataEntryDbContext context) : GenericRepository<ClientStatus>(context), IClientStatusRepository
    {

        /// <summary>
        /// Busca todos os status de cliente ativos
        /// </summary>
        /// <returns>Lista de status ativos ordenados por SortOrder</returns>
        public async Task<IEnumerable<ClientStatus>> GetActiveAsync()
        {
            return await _context.Set<ClientStatus>()
                .Where(cs => cs.IsActive)
                .OrderBy(cs => cs.SortOrder)
                .ThenBy(cs => cs.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Busca status de cliente por código
        /// </summary>
        /// <param name="code">Código do status</param>
        /// <returns>Status do cliente ou null se não encontrado</returns>
        public async Task<ClientStatus?> GetByCodeAsync(string code)
        {
            return await _context.Set<ClientStatus>()
                .FirstOrDefaultAsync(cs => cs.Code == code);
        }

        /// <summary>
        /// Busca status de cliente por ID
        /// </summary>
        /// <param name="id">ID do status</param>
        /// <returns>Status do cliente ou null se não encontrado</returns>
        public async Task<ClientStatus?> GetByIdAsync(int id)
        {
            return await _context.Set<ClientStatus>()
                .FirstOrDefaultAsync(cs => cs.ClientStatusID == id);
        }

        /// <summary>
        /// Busca todos os status de cliente ordenados por SortOrder
        /// </summary>
        /// <returns>Lista de todos os status ordenados</returns>
        public async Task<IEnumerable<ClientStatus>> GetAllOrderedAsync()
        {
            return await _context.Set<ClientStatus>()
                .OrderBy(cs => cs.SortOrder)
                .ThenBy(cs => cs.Name)
                .ToListAsync();
        }
    }
}
