using DataEntry.Client.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.Interfaces
{
    public interface ICountryStatesSAPService
    {
        Task<IEnumerable<CountryStatesSAP>> GetAllAsync();
        Task<IEnumerable<CountryStatesSAP>> GetByCountryAsync(string countryPrefix);
        Task<CountryStatesSAP> GetByIdAsync(int id);
    }
}