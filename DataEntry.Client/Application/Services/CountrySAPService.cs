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
    public class CountrySAPService : ICountrySAPService
    {
        private readonly ICountrySAPDomainService _domainService;

        public CountrySAPService(ICountrySAPDomainService domainService)
        {
            _domainService = domainService;
        }

        public async Task<IEnumerable<CountrySAP>> GetAllAsync()
        {
            return await _domainService.GetAllAsync();
        }

        public async Task<CountrySAP> GetByIdAsync(int id)
        {
            return await _domainService.GetByIdAsync(id);
        }

        public async Task<CountrySAP> GetByPrefixAsync(string countryPrefix)
        {
            return await _domainService.GetByPrefixAsync(countryPrefix);
        }

        public async Task<CountrySAP> FindAsync(int? countryID = null, string? countryName = null, string? countryPrefix = null)
        {
            return await _domainService.FindAsync(countryID,countryName, countryPrefix);
        }
    }
}