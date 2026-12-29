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
    public class CountrySAPDomainService : ICountrySAPDomainService
    {
        private readonly ICountrySAPRepository _repository;

        public CountrySAPDomainService(ICountrySAPRepository repository)
        {
            _repository = repository;
        }

        public async Task<CountrySAP?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task<CountrySAP?> GetByPrefixAsync(string countryPrefix) => await _repository.GetByPrefixAsync(countryPrefix);

        public async Task<IEnumerable<CountrySAP>> GetAllAsync() => await _repository.GetAllAsync();

        public async Task CreateAsync(CountrySAP entity)
        {
            // regras de domínio podem ser inseridas aqui
            await _repository.AddAsync(entity);
        }

        public async Task UpdateAsync(CountrySAP entity)
        {
            await _repository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<CountrySAP?> FindAsync(int? countryID = null, string? countryName = null, string? countryPrefix = null)
        {
            return await _repository.FindAsync(countryID, countryName, countryPrefix);
        } 
    }
}