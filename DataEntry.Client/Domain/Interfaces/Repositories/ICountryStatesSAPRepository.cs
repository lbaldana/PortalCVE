using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface ICountryStatesSAPRepository : IRepository<CountryStatesSAP>
    {
        Task<IEnumerable<CountryStatesSAP>> GetAllAsync();
        Task<CountryStatesSAP?> GetByIdAsync(int id);
        Task AddAsync(CountryStatesSAP entity);
        void Update(CountryStatesSAP entity);
        void Delete(CountryStatesSAP entity);
        Task<bool> ExistsAsync(int id);

        Task<IEnumerable<CountryStatesSAP>> GetByCountryAsync(string countryPrefix);
    }
}
