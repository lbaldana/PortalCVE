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
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Infrastructure.Repositories
{
    public class CountrySAPRepository(DataEntryDbContext context) : GenericRepository<CountrySAP>(context), ICountrySAPRepository
    {
        public async Task<IEnumerable<CountrySAP>> GetAllAsync()
        {
            return await _context.Set<CountrySAP>()
                                 .AsNoTracking()
                                 .OrderBy(c => c.CountryName)
                                 .ToListAsync();
        }

        public async Task<CountrySAP?> GetByIdAsync(int id)
        {
            return await _context.Set<CountrySAP>()
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(c => c.CountryID == id);
        }

        public async Task AddAsync(CountrySAP entity)
        {
            await _context.Set<CountrySAP>().AddAsync(entity);
        }

        public void Update(CountrySAP entity)
        {
            _context.Set<CountrySAP>().Update(entity);
        }

        public void Delete(CountrySAP entity)
        {
            _context.Set<CountrySAP>().Remove(entity);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Set<CountrySAP>().AnyAsync(c => c.CountryID == id);
        }

        public async Task<CountrySAP?> GetByPrefixAsync(string countryPrefix)
        {
            if (string.IsNullOrWhiteSpace(countryPrefix))
                return null;

            var prefix = countryPrefix.Trim().ToUpperInvariant();

            return await _context.Set<CountrySAP>()
                                 .AsNoTracking()
                                 .OrderBy(c => c.CountryName)
                                 .FirstOrDefaultAsync(c => c.CountryPrefix != null && c.CountryPrefix.ToUpper() == prefix);
        }

        public async Task<CountrySAP?> FindAsync(
                                    int? countryID = null,
                                    string? countryName = null,
                                    string? countryPrefix = null)
        {
            var query = _context.Set<CountrySAP>().AsQueryable();

            // Aplica OR para retornar se qualquer um dos campos for encontrado
            query = query.Where(c =>
                (countryID != null && c.CountryID == countryID) ||
                (!string.IsNullOrEmpty(countryName) && c.CountryName == countryName) ||
                (!string.IsNullOrEmpty(countryPrefix) && c.CountryPrefix == countryPrefix)
            );

            return await query
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }



    }
}