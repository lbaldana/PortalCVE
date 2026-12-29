using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    public interface IFaixasCEPDomainService : IGenericDomainService<FaixasCEP>
    {
        Task<IEnumerable<FaixasCEP>> GetByLocalidadeUFAsync(string localidade, string uf);
    }
}
