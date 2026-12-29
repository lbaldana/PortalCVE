using DataEntry.Client.Domain.Entities;

namespace DataEntry.Client.Application.Interfaces
{
    /// <summary>
    /// Interface do serviço de aplicação BCKApprovalHistory (Background Check Approval History)
    /// </summary>
    public interface IBCKApprovalHistoryService
    {
        /// <summary>
        /// Insere um novo BCK Approval History
        /// </summary>
        /// <param name="bckApprovalHistory"></param>
        /// <returns></returns>
        Task<BCKApprovalHistory> AddAsync(BCKApprovalHistory bckApprovalHistory);

        /// <summary>
        /// Checa se o executivo aprovou os pesquisados
        /// </summary>
        /// <param name="clientId"></param>
        /// <param name="bckId"></param>
        /// <returns></returns>
        Task<bool> isApprovedAsync(int clientId, int bckId);

        Task<BCKApprovalHistory> GetByIdAsync(int id);
    }
}
