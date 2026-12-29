using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;

namespace DataEntry.Infrastructure.Repositories
{
    public class BCKRepository(DataEntryDbContext context) : GenericRepository<BCK>(context), IBCKRepository
    {
        /// <summary>
        /// Busca BCK por cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>BCK do cliente ou null se não existir</returns>
        public async Task<BCK?> GetByClientAsync(int clientId)
        {
            // Este método não é mais usado, pois os dados são buscados via GetByIdWithRelationsAsync
            // Retornar null para manter compatibilidade
            return null;
        }


        // <summary>
        /// Retorna o BCK corrente do cliente.
        /// Regra: último BCK criado (sistema não permite múltiplos ativos).
        /// </summary>

        public async Task<BCK?> GetCurrentBCKAsync(int clientId)
        {
            return await _context.Set<BCK>()
                .Where(b => b.ClientId == clientId)
                .OrderByDescending(b => b.BCKCreation_SN)
                .FirstOrDefaultAsync();

        }

    }
}
