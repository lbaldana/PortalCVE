using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using DataEntry.Client.Application.DTOs;
using DataEntry.Identity.Domain.Entities;

namespace DataEntry.Infrastructure.Repositories
{
    public class FaixasCEPRepository(DataEntryDbContext context) : GenericRepository<FaixasCEP>(context), IFaixasCEPRepository
    {
        /// <summary>
        /// Busco Faixas de CEP por localidade
        /// </summary>
        /// <param name="localidade"></param>
        /// <param name="uf"></param>
        /// <returns></returns>
        public async Task<IEnumerable<FaixasCEP>> GetByLocalidadeUFAsync(string localidade, string uf)
        {
            return await _context.Set<FaixasCEP>()
               .Where(f => f.Localidade == localidade && f.UF == uf)
               .ToListAsync();

        }

    }
}
 