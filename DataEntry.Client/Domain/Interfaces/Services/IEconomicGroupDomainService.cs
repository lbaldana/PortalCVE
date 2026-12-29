using DataEntry.Client.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    public interface IEconomicGroupDomainService
    {
        Task<IEnumerable<EconomicGroup>> SearchGroupsAsync(
           int? grupoEmprCod = 0,
           string? groupName = null);

        Task<EconomicGroup?> GetByIdAsync(int id);
        Task<IEnumerable<EconomicGroup>> GetAllAsync();
        Task<EconomicGroup> AddEconomicGroupAsync(EconomicGroup entity);
        Task UpdateAsync(EconomicGroup entity);
        Task DeleteAsync(int id);
    }
}
