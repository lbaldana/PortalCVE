using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IEconomicGroupRepository : IRepository<EconomicGroup>
    {
        Task<IEnumerable<EconomicGroup>> SearchGroupsAsync(
           int? grupoEmprCod = 0,
           string? groupName = null);

        Task<EconomicGroup?> GetByIdAsync(int id);
        Task<IEnumerable<EconomicGroup>> GetAllAsync();
        Task AddAsync(EconomicGroup entity);
        Task UpdateAsync(EconomicGroup entity);
        Task DeleteAsync(int id);
    }
}
