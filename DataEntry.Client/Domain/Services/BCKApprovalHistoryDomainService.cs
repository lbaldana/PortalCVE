using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Client.Domain.Services
{
    public class BCKApprovalHistoryDomainService(
        IBCKApprovalHistoryRepository bckApprovalHistoryRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<BCKApprovalHistory>(bckApprovalHistoryRepository, unitOfWork), IBCKApprovalHistoryDomainService
    {

        private readonly IBCKApprovalHistoryRepository _bckApprovalHistoryRepository = bckApprovalHistoryRepository ?? throw new ArgumentNullException(nameof(_repository));

        public async Task<BCKApprovalHistory> AddAsync(BCKApprovalHistory entity)
        {
            await _bckApprovalHistoryRepository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            return entity;
        }

        public async Task<bool> isApprovedAsync(int clientId, int bckId)
        {
            return await _bckApprovalHistoryRepository.isApprovedAsync(clientId, bckId);
        }

        public async Task<BCKApprovalHistory> GetByIdAsync(int id) => await _bckApprovalHistoryRepository.GetByIdAsync(id);

        public async Task<bool> ExistsApprovedAsync(int bckId)
        {
            return await _repository.ExistsAsync(bckId);
        }

    }
}


