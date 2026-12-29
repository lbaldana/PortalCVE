using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    public interface IBCKApprovalHistoryDomainService : IGenericDomainService<BCKApprovalHistory>
    {
        Task<BCKApprovalHistory> AddAsync(BCKApprovalHistory bckApprovalHistory);

        Task<bool> isApprovedAsync(int clientId, int bckId);

        Task<BCKApprovalHistory?> GetByIdAsync(int id);

        Task<bool> ExistsApprovedAsync(int bckId);
    }
}
