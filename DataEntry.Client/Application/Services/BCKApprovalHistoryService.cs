using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Client.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using DataEntry.Client.Domain.Entities;

namespace DataEntry.Client.Application.Services
{
    /// <summary>
    /// Serviço de aplicação para pessoas BCK (Background Check)
    /// </summary>
    public class BCKApprovalHistoryService : IBCKApprovalHistoryService
    {
        private readonly IBCKApprovalHistoryDomainService _bckApprovalHistoryDomainService;

        public BCKApprovalHistoryService(IBCKApprovalHistoryDomainService bckApprovalHistoryDomainService)
        {
            _bckApprovalHistoryDomainService = bckApprovalHistoryDomainService;
        }

        public async Task<BCKApprovalHistory> AddAsync(BCKApprovalHistory bckApprovalHistory) => await _bckApprovalHistoryDomainService.AddAsync(bckApprovalHistory);

        public async Task<bool> isApprovedAsync(int clientId, int bckId)
        {
            bool isApproved = false;

            return isApproved = await _bckApprovalHistoryDomainService.isApprovedAsync(clientId, bckId);

        }

        public async Task<BCKApprovalHistory> GetByIdAsync(int id) => await _bckApprovalHistoryDomainService.GetByIdAsync(id);
    }
}
