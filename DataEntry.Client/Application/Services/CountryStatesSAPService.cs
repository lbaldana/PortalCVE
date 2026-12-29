using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.Services
{
    public class CountryStatesSAPService : ICountryStatesSAPService
    {
        private readonly ICountryStatesSAPDomainService _domainService;

        public CountryStatesSAPService(ICountryStatesSAPDomainService domainService)
        {
            _domainService = domainService;
        }

        public async Task<IEnumerable<CountryStatesSAP>> GetAllAsync()
        {
            return await _domainService.GetAllAsync();
        }

        public async Task<IEnumerable<CountryStatesSAP>> GetByCountryAsync(string countryPrefix)
        {
            return await _domainService.GetByCountryAsync(countryPrefix);
        }

        public async Task<CountryStatesSAP> GetByIdAsync(int id)
        {
            return await _domainService.GetByIdAsync(id);
        }
    }
}