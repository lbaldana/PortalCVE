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
    public class TaxonomyCNAEDomainService : ITaxonomyCNAEDomainService
    {
        private readonly ITaxonomyCNAERepository _repository;

        public TaxonomyCNAEDomainService(ITaxonomyCNAERepository repository)
        {
            _repository = repository;
        }

        public async Task<TaxonomyCNAE> GetByCodeAsync(string codigoCNAE) => await _repository.GetByCodeAsync(codigoCNAE);

        public async Task<TaxonomyCNAE> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);

        public async Task<IEnumerable<TaxonomyCNAE>> GetAllAsync() => await _repository.GetAllAsync();

        public async Task CreateAsync(TaxonomyCNAE entity)
        {
            // aqui poderiam entrar regras de domínio
            await _repository.AddAsync(entity);
        }

        public async Task UpdateAsync(TaxonomyCNAE entity)
        {
            await _repository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<TaxonomyCNAE>> GetAllIndustriesAsync() => await _repository.GetAllIndustriesAsync();

        public async Task<IEnumerable<TaxonomyCNAE>> GetByIndustryAsync(string industry) => await _repository.GetByIndustryAsync(industry);
        public async Task<IEnumerable<TaxonomyCNAE>> GetSectorByIndustryAsync(string industry) => await _repository.GetSectorByIndustryAsync(industry);
        public async Task<IEnumerable<TaxonomyCNAE>> GetSubSectorBySectorAsync(string sector) => await _repository.GetSubSectorBySectorAsync(sector);

        public async Task<IEnumerable<TaxonomyCNAE>> GetCNAEByFiltersAsync(string industry, string sector, string subSector)
        {
            return await _repository.GetCNAEByFiltersAsync(industry, sector, subSector);
        }
    }

}
