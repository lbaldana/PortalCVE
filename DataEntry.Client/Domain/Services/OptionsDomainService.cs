using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;

namespace DataEntry.Client.Domain.Services
{
    public class OptionsDomainService(
        ILocalizationRepository localizationRepository,
        IOrganizationTypeRepository organizationTypeRepository,
        ICategoryRepository categoryRepository,
        IClientProgramRepository clientProgramRepository,
        IPrivateClientCategoryRepository privateClientCategoryRepository,
        IBCKPersonnelTypesRepository bckPersonnelTypesRepository,
        IBCKTypesRepository bckTypesRepository,
        IBCKBusinessTypesRepository bckBusinessTypesRepository,
        IClientStatusRepository clientStatusRepository) : IOptionsDomainService
    {
        private readonly ILocalizationRepository _localizationRepository = localizationRepository ?? throw new ArgumentNullException(nameof(localizationRepository));
        private readonly IOrganizationTypeRepository _organizationTypeRepository = organizationTypeRepository ?? throw new ArgumentNullException(nameof(organizationTypeRepository));
        private readonly ICategoryRepository _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
        private readonly IClientProgramRepository _clientProgramRepository = clientProgramRepository ?? throw new ArgumentNullException(nameof(clientProgramRepository));
        private readonly IPrivateClientCategoryRepository _privateClientCategoryRepository = privateClientCategoryRepository ?? throw new ArgumentNullException(nameof(privateClientCategoryRepository));
        private readonly IBCKPersonnelTypesRepository _bckPersonnelTypesRepository = bckPersonnelTypesRepository ?? throw new ArgumentNullException(nameof(bckPersonnelTypesRepository));
        private readonly IBCKTypesRepository _bckTypesRepository = bckTypesRepository ?? throw new ArgumentNullException(nameof(bckTypesRepository));
        private readonly IBCKBusinessTypesRepository _bckBusinessTypesRepository = bckBusinessTypesRepository ?? throw new ArgumentNullException(nameof(bckBusinessTypesRepository));
        private readonly IClientStatusRepository _clientStatusRepository = clientStatusRepository ?? throw new ArgumentNullException(nameof(clientStatusRepository));

        public async Task<IEnumerable<Localization>> GetActiveLocalizationsAsync()
        {
            return await _localizationRepository.GetActiveLocalizationsAsync();
        }

        public async Task<IEnumerable<OrganizationType>> GetActiveOrganizationTypesAsync()
        {
            return await _organizationTypeRepository.GetActiveOrganizationTypesAsync();
        }

        public async Task<IEnumerable<Category>> GetActiveCategoriesAsync()
        {
            return await _categoryRepository.GetActiveCategoriesAsync();
        }

        public async Task<IEnumerable<ClientProgram>> GetActiveClientProgramsAsync()
        {
            return await _clientProgramRepository.GetActiveAsync();
        }

        public async Task<IEnumerable<PrivateClientCategory>> GetActivePrivateClientCategoriesAsync()
        {
            return await _privateClientCategoryRepository.GetActiveAsync();
        }

        public async Task<IEnumerable<BCKPersonnelTypes>> GetActiveBCKPersonnelTypesAsync()
        {
            return await _bckPersonnelTypesRepository.GetActiveAsync();
        }

        public async Task<IEnumerable<BCKTypes>> GetActiveBCKTypesAsync()
        {
            return await _bckTypesRepository.GetActiveAsync();
        }

        public async Task<IEnumerable<ClientStatus>> GetActiveClientStatusesAsync()
        {
            return await _clientStatusRepository.GetActiveAsync();
        }

        public async Task<IEnumerable<BCKBusinessTypes>> GetBCKBusinessTypesAsync()
        {
            return await _bckBusinessTypesRepository.GetAsync();
        }
    }
}
