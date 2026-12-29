using AutoMapper;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.Services
{
    public class EconomicGroupService : IEconomicGroupService
    {
        private readonly IEconomicGroupDomainService _domainService;

        public EconomicGroupService(IEconomicGroupDomainService domainService)
        {
            _domainService = domainService;
        }

        public async Task<IEnumerable<EconomicGroup>> SearchGroupsAsync(
            int? grupoEmprCod = 0,
            string? groupName = null)
        {
            var groups = await _domainService.SearchGroupsAsync(grupoEmprCod, groupName);

            return groups;
        }

        public async Task<EconomicGroup> GetByIdAsync(int id) => await _domainService.GetByIdAsync(id);

        public async Task<IEnumerable<EconomicGroup>> GetAllOptionsAsync() => await _domainService.GetAllAsync();

        public async Task<EconomicGroup> AddEconomicGroupAsync(EconomicGroup entity) => await _domainService.AddEconomicGroupAsync(entity);

        public async Task UpdateAsync(EconomicGroup entity) => await _domainService.UpdateAsync(entity);

        public async Task DeleteAsync(int id) => await _domainService.DeleteAsync(id);
    }
}
