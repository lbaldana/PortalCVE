using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class PersonRepository(DataEntryDbContext context) : GenericRepository<Person>(context), IPersonRepository
    {
        public async Task<Person?> GetByDocumentNumberAsync(string documentNumber)
        {
            return await _context.Set<Person>()
                .Include(p => p.PersonContacts)
                .FirstOrDefaultAsync(p => p.DocumentNumber == documentNumber && p.IsActive);
        }

        public async Task<IEnumerable<Person>> GetByNameAsync(string firstName, string lastName)
        {
            return await _context.Set<Person>()
                .Where(p => p.FirstName == firstName && p.LastName == lastName && p.IsActive)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Person> People, int TotalCount)> SearchPeopleAsync(
            string? searchTerm = null,
            int page = 1,
            int pageSize = 50)
        {
            var query = _context.Set<Person>()
                .Include(p => p.PersonContacts)
                .Where(p => p.IsActive);

            // Filtros
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(p => 
                    EF.Functions.Like(p.FirstName, $"%{searchTerm}%") ||
                    EF.Functions.Like(p.LastName, $"%{searchTerm}%") ||
                    EF.Functions.Like(p.DocumentNumber, $"%{searchTerm}%"));
            }

            var totalCount = await query.CountAsync();
            
            var people = await query
                .OrderBy(p => p.FirstName)
                .ThenBy(p => p.LastName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (people, totalCount);
        }
    }
} 