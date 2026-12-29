using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Services
{
    public class CountryStatesSAPDomainService : ICountryStatesSAPDomainService
    {
        private readonly ICountryStatesSAPRepository _repository;

        public CountryStatesSAPDomainService(ICountryStatesSAPRepository repository)
        {
            _repository = repository;
        }

        public async Task<CountryStatesSAP?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task<IEnumerable<CountryStatesSAP>> GetByCountryAsync(string countryPrefix) =>
            await _repository.GetByCountryAsync(countryPrefix);

        public async Task<IEnumerable<CountryStatesSAP>> GetAllAsync() => await _repository.GetAllAsync();

        public async Task CreateAsync(CountryStatesSAP entity)
        {
            // regras de domínio podem ser inseridas aqui
            await _repository.AddAsync(entity);
        }

        public async Task UpdateAsync(CountryStatesSAP entity)
        {
            await _repository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}