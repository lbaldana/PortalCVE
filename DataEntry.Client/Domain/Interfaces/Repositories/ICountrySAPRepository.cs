using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface ICountrySAPRepository : IRepository<CountrySAP>
    {
        Task<IEnumerable<CountrySAP>> GetAllAsync();
        Task<CountrySAP?> GetByIdAsync(int id);
        Task AddAsync(CountrySAP entity);
        void Update(CountrySAP entity);
        void Delete(CountrySAP entity);
        Task<bool> ExistsAsync(int id);
        Task<CountrySAP?> GetByPrefixAsync(string countryPrefix);

        Task<CountrySAP?> FindAsync(int? countryID, string? countryName, string? countryPrefix);
    }
}