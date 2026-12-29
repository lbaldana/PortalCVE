using DataEntry.Client.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.Interfaces
{
    public interface ICountrySAPService
    {
        Task<IEnumerable<CountrySAP>> GetAllAsync();
        Task<CountrySAP> GetByIdAsync(int id);
        Task<CountrySAP> GetByPrefixAsync(string countryPrefix);

        Task<CountrySAP?> FindAsync(int? countryID, string? countryName, string? countryPrefix);
    }
}
