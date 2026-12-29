using Microsoft.EntityFrameworkCore;
using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Identity.Domain.Entities;
using DataEntry.Identity.Domain.Interfaces.Repositories;

namespace DataEntry.Infrastructure.Repositories
{
    public class DocumentsTypeRepository(DataEntryDbContext context) : GenericRepository<DocumentsType>(context), IDocumentsTypeRepository
    {
        public async Task<IEnumerable<DocumentsType>> GetActiveDocumentTypesAsync()
        {
            return await _context.Set<DocumentsType>()
                .Where(dt => dt.IsActive && dt.Code != "NA")
                .Where(dt => dt.Code == "CPF" || dt.Code == "CNPJ" || dt.Code == "NIF")
                .OrderBy(dt => dt.Name)
                .ToListAsync();
        }

        public async Task<DocumentsType?> GetByCodeAsync(string code)
        {
            return await _context.Set<DocumentsType>()
                .FirstOrDefaultAsync(dt => dt.Code == code && dt.IsActive);
        }
    }
}
