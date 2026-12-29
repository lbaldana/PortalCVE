using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IBCKApprovalHistoryRepository : IRepository<BCKApprovalHistory>
    {
        Task<BCKApprovalHistory> AddAsync(BCKApprovalHistory bckApprovalHistory);

        Task<bool> isApprovedAsync(int clientId, int bckId);

        Task<BCKApprovalHistory?> GetByIdAsync(int id);

        Task<bool> ExistsAsync(int bckId);
    }
}
