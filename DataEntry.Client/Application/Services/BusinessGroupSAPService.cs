using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.Services
{
    public class BusinessGroupSAPService : IBusinessGroupSAPService
    {
        private readonly IBusinessGroupSAPDomainService _domainService;

        public BusinessGroupSAPService(IBusinessGroupSAPDomainService domainService)
        {
            _domainService = domainService;
        }

        public async Task<IEnumerable<BusinessGroupSAP>> SearchGroupsAsync(
            int? grupoEmprCod = 0,
            string? groupName = null)
        {
            var groups = await _domainService.SearchGroupsAsync(grupoEmprCod, groupName);

            return groups;
        }

        public async Task<BusinessGroupSAP> GetByIdAsync(int id) => await _domainService.GetByIdAsync(id);

        public async Task<IEnumerable<BusinessGroupSAP>> GetAllOptionsAsync() => await _domainService.GetAllAsync();

        public async Task<BusinessGroupSAP> AddBusinessGroupSAPAsync(BusinessGroupSAP entity) => await _domainService.AddBusinessGroupSAPAsync(entity);

        public async Task UpdateAsync(BusinessGroupSAP entity) => await _domainService.UpdateAsync(entity);

        public async Task DeleteAsync(int id) => await _domainService.DeleteAsync(id);
    }
}
