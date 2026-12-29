using DataEntry.Client.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    public interface ITaxonomyCNAEDomainService
    {
        Task<TaxonomyCNAE> GetByCodeAsync(string codigoCNAE);
        Task<TaxonomyCNAE> GetByIdAsync(int id);
        Task<IEnumerable<TaxonomyCNAE>> GetAllAsync();
        Task CreateAsync(TaxonomyCNAE entity);
        Task UpdateAsync(TaxonomyCNAE entity);
        Task DeleteAsync(int id);
        Task<IEnumerable<TaxonomyCNAE>> GetAllIndustriesAsync();
        Task<IEnumerable<TaxonomyCNAE>> GetByIndustryAsync(string industry);
        Task<IEnumerable<TaxonomyCNAE>> GetSectorByIndustryAsync(string industry);
        Task<IEnumerable<TaxonomyCNAE>> GetSubSectorBySectorAsync(string sector);
        Task<IEnumerable<TaxonomyCNAE>> GetCNAEByFiltersAsync(string industry, string sector, string subSector);

    }

}
