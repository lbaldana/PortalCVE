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
    public class TaxonomyCNAERepository(DataEntryDbContext context) : GenericRepository<TaxonomyCNAE>(context), ITaxonomyCNAERepository
    {
        public async Task<TaxonomyCNAE> GetByCodeAsync(string codigoCNAE)
        {
            var query = _context.Set<TaxonomyCNAE>().AsQueryable();

            query = query.Where(c => c.CodigoCNAE == codigoCNAE);

            TaxonomyCNAE taxonomyCNAE = await query
                .FirstOrDefaultAsync();

            return (taxonomyCNAE);
        }

        public async Task<TaxonomyCNAE> GetByIdAsync(int id)
        {
            return await _context.Set<TaxonomyCNAE>().FindAsync(id);
        }

        public async Task<IEnumerable<TaxonomyCNAE>> GetAllAsync()
        {
            return await _context.Set<TaxonomyCNAE>().ToListAsync();
        }

        public async Task AddAsync(TaxonomyCNAE entity)
        {
            await _context.Set<TaxonomyCNAE>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TaxonomyCNAE entity)
        {
            _context.Set<TaxonomyCNAE>().Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _context.Set<TaxonomyCNAE>().Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<TaxonomyCNAE>> GetAllIndustriesAsync()
        {
            return await _context.Set<TaxonomyCNAE>()
                .Select(c => new TaxonomyCNAE
                {
                    Industria = c.Industria
                })
                .Distinct()
                .ToListAsync();
        }

        public async Task<IEnumerable<TaxonomyCNAE>> GetByIndustryAsync(string industry)
        {
            return await _context.Set<TaxonomyCNAE>()
                .Where(c => EF.Functions.Like(c.Industria, $"%{industry}%"))
                .Select(c => new TaxonomyCNAE
                {
                    Industria = c.Industria
                })
                .Distinct() 
                .ToListAsync();
        }

        public async Task<IEnumerable<TaxonomyCNAE>> GetSectorByIndustryAsync(string industry)
        {
            return await _context.Set<TaxonomyCNAE>()
                .Where(c => c.Industria == industry)
                .Select(c => new TaxonomyCNAE
                {
                    Setor = c.Setor
                })
                .Distinct()
                .ToListAsync();
        }

        public async Task<IEnumerable<TaxonomyCNAE>> GetSubSectorBySectorAsync(string sector)
        {
            return await _context.Set<TaxonomyCNAE>()
                .Where(c => c.Setor == sector)
                .Select(c => new TaxonomyCNAE
                {
                    Subsegmento = c.Subsegmento
                })
                .Distinct()
                .ToListAsync();
        }

        public async Task<IEnumerable<TaxonomyCNAE>> GetCNAEByFiltersAsync(string? industry, string? sector, string? subSector)
        {
            var query = _context.Set<TaxonomyCNAE>().AsQueryable();

            if (!string.IsNullOrWhiteSpace(industry))
                query = query.Where(c => c.Industria == industry);

            if (!string.IsNullOrWhiteSpace(sector))
                query = query.Where(c => c.Setor == sector);

            if (!string.IsNullOrWhiteSpace(subSector))
                query = query.Where(c => c.Subsegmento == subSector);

            return await query
                .Select(c => new TaxonomyCNAE
                {
                    CodigoCNAE = c.CodigoCNAE,
                    DescricaoCNAE = c.DescricaoCNAE
                })
                .ToListAsync();
        }
    }

}
