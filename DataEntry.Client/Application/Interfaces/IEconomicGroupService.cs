using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.Interfaces
{
    public interface IEconomicGroupService
    {
        Task<IEnumerable<EconomicGroup>> SearchGroupsAsync(
           int? grupoEmprCod = 0,
            string? groupName = null);

        Task<EconomicGroup> GetByIdAsync(int id);
        Task<IEnumerable<EconomicGroup>> GetAllOptionsAsync();
        Task<EconomicGroup> AddEconomicGroupAsync(EconomicGroup entity);
        Task UpdateAsync(EconomicGroup entity);
        Task DeleteAsync(int id);
    }
}
