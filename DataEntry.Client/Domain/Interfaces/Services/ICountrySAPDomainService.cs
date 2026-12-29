using DataEntry.Client.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    public interface ICountrySAPDomainService
    {
        Task<CountrySAP?> GetByIdAsync(int id);
        Task<CountrySAP?> GetByPrefixAsync(string countryPrefix);
        Task<IEnumerable<CountrySAP>> GetAllAsync();
        Task CreateAsync(CountrySAP entity);
        Task UpdateAsync(CountrySAP entity);
        Task DeleteAsync(int id);
        Task<CountrySAP?> FindAsync(int? countryID, string? countryName, string? countryPrefix);
    }
}
