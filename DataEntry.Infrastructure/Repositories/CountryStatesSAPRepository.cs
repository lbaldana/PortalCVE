using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.ValueObjects;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Infrastructure.Repositories
{
    public class CountryStatesSAPRepository(DataEntryDbContext context) : GenericRepository<CountryStatesSAP>(context), ICountryStatesSAPRepository
    {
        public async Task<IEnumerable<CountryStatesSAP>> GetAllAsync()
        {
            return await _context.Set<CountryStatesSAP>()
                                 .Include(c => c.States)
                                 .OrderBy(c => c.StatesName)
                                 .ToListAsync();
        }

        public async Task<CountryStatesSAP?> GetByIdAsync(int id)
        {
            return await _context.Set<CountryStatesSAP>()
                                 .Include(c => c.States)
                                 .OrderBy(c => c.StatesName)
                                 .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddAsync(CountryStatesSAP entity)
        {
            await _context.Set<CountryStatesSAP>().AddAsync(entity);
        }

        public void Update(CountryStatesSAP entity)
        {
            _context.Set<CountryStatesSAP>().Update(entity);
        }

        public void Delete(CountryStatesSAP entity)
        {
            _context.Set<CountryStatesSAP>().Remove(entity);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Set<CountryStatesSAP>().AnyAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<CountryStatesSAP>> GetByCountryAsync(string countryPrefix)
        {
            return await _context.Set<CountryStatesSAP>()
                                 .Where(s => s.CountryPrefix == countryPrefix)
                                 .OrderBy(c => c.StatesName)
                                 .ToListAsync();
        }
    }
}