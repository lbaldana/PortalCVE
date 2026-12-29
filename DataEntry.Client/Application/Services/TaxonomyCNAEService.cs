using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Services;

public class TaxonomyCNAEService : ITaxonomyCNAEService
{
    private readonly ITaxonomyCNAEDomainService _domainService;

    public TaxonomyCNAEService(ITaxonomyCNAEDomainService domainService)
    {
        _domainService = domainService;
    }

    public async Task<TaxonomyCNAE> GetByCodeAsync(string codigoCNAE) => await _domainService.GetByCodeAsync(codigoCNAE);

    public async Task<TaxonomyCNAE> GetByIdAsync(int id) => await _domainService.GetByIdAsync(id);

    public async Task<IEnumerable<TaxonomyCNAE>> GetAllOptionsAsync() => await _domainService.GetAllAsync();

    public async Task CreateAsync(TaxonomyCNAE entity) => await _domainService.CreateAsync(entity);

    public async Task UpdateAsync(TaxonomyCNAE entity) => await _domainService.UpdateAsync(entity);

    public async Task DeleteAsync(int id) => await _domainService.DeleteAsync(id);

    public async Task<IEnumerable<TaxonomyCNAE>> GetAllIndustriesAsync() => await _domainService.GetAllIndustriesAsync();

    public async Task<IEnumerable<TaxonomyCNAE>> GetByIndustryAsync(string industry) => await _domainService.GetByIndustryAsync(industry);

    public async Task<IEnumerable<TaxonomyCNAE>> GetSectorByIndustryAsync(string industry) => await _domainService.GetSectorByIndustryAsync(industry);

    public async Task<IEnumerable<TaxonomyCNAE>> GetSubSectorBySectorAsync(string sector) => await _domainService.GetSubSectorBySectorAsync(sector);

    public async Task<IEnumerable<TaxonomyCNAE>> GetCNAEByFiltersAsync(string industry, string sector, string subSector) => await _domainService.GetCNAEByFiltersAsync(industry, sector, subSector);    

}
