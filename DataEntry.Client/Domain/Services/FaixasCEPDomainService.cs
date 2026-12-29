using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Client.Domain.Services
{
    public class FaixasCEPDomainService(
        IFaixasCEPRepository faixasCEPRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<FaixasCEP>(faixasCEPRepository, unitOfWork), IFaixasCEPDomainService
    {
        private readonly IFaixasCEPRepository _faixasCEPRepository = faixasCEPRepository ?? throw new ArgumentNullException(nameof(_repository));

        public async Task<IEnumerable<FaixasCEP>> GetByLocalidadeUFAsync(string localidade, string uf)
        { 
            return await _faixasCEPRepository.GetByLocalidadeUFAsync(localidade, uf);
        }
    }
}
