using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Enums;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    public class BCKApprovalHistoryRepository(DataEntryDbContext context) : GenericRepository<BCKApprovalHistory>(context), IBCKApprovalHistoryRepository
    {
        public async Task<bool> isApprovedAsync(int clientId, int bckId)
        {
            var entity = await _context.Set<BCKApprovalHistory>()
                .FirstOrDefaultAsync(bah => bah.ClientId == clientId && 
                                        bah.BCKId == bckId &&
                                        bah.ApprovalStatusId == BCKApprovalStatusEnum.Approved.GetHashCode());

            if(entity != null)
                return true;
            else 
                return false;
        }

        public async Task AddAsync(BCKApprovalHistory entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            entity.BCKApprovalHistoryId = 0;

            await _context.Set<BCKApprovalHistory>().AddAsync(entity);
            await _context.SaveChangesAsync();

        }

        public async Task<BCKApprovalHistory?> GetByIdAsync(int id) =>
          await _context.Set<BCKApprovalHistory>().FindAsync(id);

        public async Task<bool> ExistsAsync(int bckId)
        {
            return await _context.Set<BCKApprovalHistory>()
                .AnyAsync(x =>
                    x.BCKId == bckId &&
                    x.ApprovalStatusId == BCKApprovalStatusEnum.Approved.GetHashCode()
                );
        }




    }
}
