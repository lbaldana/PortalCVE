using DataEntry.Client.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.Interfaces
{
    public interface IBusinessGroupSAPService
    {
        Task<IEnumerable<BusinessGroupSAP>> SearchGroupsAsync(
          int? grupoEmprCod = 0,
           string? groupName = null);

        Task<BusinessGroupSAP> GetByIdAsync(int id);
        Task<IEnumerable<BusinessGroupSAP>> GetAllOptionsAsync();
        Task<BusinessGroupSAP> AddBusinessGroupSAPAsync(BusinessGroupSAP entity);
        Task UpdateAsync(BusinessGroupSAP entity);
        Task DeleteAsync(int id);
    }
}
