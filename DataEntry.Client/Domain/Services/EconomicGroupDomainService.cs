using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Services
{
    public class EconomicGroupDomainService(
        IEconomicGroupRepository economicGroupRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<EconomicGroup>(economicGroupRepository, unitOfWork), IEconomicGroupDomainService
    {

        private readonly IEconomicGroupRepository _economicGroupRepository = economicGroupRepository ?? throw new ArgumentNullException(nameof(_repository));


        public async Task<IEnumerable<EconomicGroup>> SearchGroupsAsync(
            int? grupoEmprCod = 0,
            string? groupName = null)
        {
            var groups = await _economicGroupRepository.SearchGroupsAsync(grupoEmprCod, groupName);

            return groups;
        }

        public async Task<EconomicGroup> GetByIdAsync(int id) => await _economicGroupRepository.GetByIdAsync(id);

        public async Task<IEnumerable<EconomicGroup>> GetAllAsync() => await _economicGroupRepository.GetAllAsync();

        public async Task<EconomicGroup> AddEconomicGroupAsync(EconomicGroup entity)
        {
            await _economicGroupRepository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            return entity;
        }

        public async Task UpdateAsync(EconomicGroup entity)
        {
            await _economicGroupRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _economicGroupRepository.DeleteAsync(id);
        }
    }
}
