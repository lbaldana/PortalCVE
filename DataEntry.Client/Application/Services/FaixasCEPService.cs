using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Client.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Logging;
using DataEntry.Client.Domain.Entities;

namespace DataEntry.Client.Application.Services
{
    public class FaixasCEPService : IFaixasCEPService
    {
        private readonly IFaixasCEPDomainService _faixasCEPDomainService;

        public FaixasCEPService(IFaixasCEPDomainService faixasCEPDomainService)
        {
            _faixasCEPDomainService = faixasCEPDomainService;
        }

        public async Task<IEnumerable<FaixasCEP>> GetByLocalidadeUFAsync(string localidade, string uf)
        {
            return await _faixasCEPDomainService.GetByLocalidadeUFAsync(localidade, uf);
        }
    }
}
