using DataEntry.Client.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    public interface ICountryStatesSAPDomainService
    {
        Task<CountryStatesSAP?> GetByIdAsync(int id);
        Task<IEnumerable<CountryStatesSAP>> GetByCountryAsync(string countryPrefix);
        Task<IEnumerable<CountryStatesSAP>> GetAllAsync();
        Task CreateAsync(CountryStatesSAP entity);
        Task UpdateAsync(CountryStatesSAP entity);
        Task DeleteAsync(int id);
    }
}
