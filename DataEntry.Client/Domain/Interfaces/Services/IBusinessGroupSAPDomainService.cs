using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    public interface IBusinessGroupSAPDomainService : IGenericDomainService<BusinessGroupSAP>
    {
        Task<IEnumerable<BusinessGroupSAP>> SearchGroupsAsync(
          int? grupoEmprCod = 0,
          string? groupName = null);

        Task<BusinessGroupSAP?> GetByIdAsync(int id);
        Task<IEnumerable<BusinessGroupSAP>> GetAllAsync();
        Task<BusinessGroupSAP> AddBusinessGroupSAPAsync(BusinessGroupSAP entity);
        Task UpdateAsync(BusinessGroupSAP entity);
        Task DeleteAsync(int id);
    }
}
