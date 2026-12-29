using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;
using DataEntry.Shared.Common.Extensions;

namespace DataEntry.Client.Domain.Services
{
    public class BusinessGroupSAPDomainService(
        IBusinessGroupSAPRepository businessRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<BusinessGroupSAP>(businessRepository, unitOfWork), IBusinessGroupSAPDomainService
    {

        private readonly IBusinessGroupSAPRepository _businessRepository = businessRepository ?? throw new ArgumentNullException(nameof(_repository));

        public async Task<BusinessGroupSAP> AddBusinessGroupSAPAsync(BusinessGroupSAP entity)
        {
            await _businessRepository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            return entity;
        }

        public async Task<IEnumerable<BusinessGroupSAP>> SearchGroupsAsync(
            int? grupoEmprCod = 0,
            string? groupName = null)
        {
            var groups = await _businessRepository.SearchGroupsAsync(grupoEmprCod, groupName);

            return groups;
        }

        public async Task<BusinessGroupSAP> GetByIdAsync(int id) => await _businessRepository.GetByIdAsync(id);

        public async Task<IEnumerable<BusinessGroupSAP>> GetAllAsync() => await _businessRepository.GetAllAsync();

        public async Task UpdateAsync(BusinessGroupSAP entity)
        {
            await _businessRepository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _businessRepository.DeleteAsync(id);
        }
    }
}

