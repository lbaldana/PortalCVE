using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Client.Domain.Services
{
    public class LogFaixaCEPDomainService(
        ILogFaixaCEPRepository logFaixasCEPRepository,
        IUnitOfWork unitOfWork) : GenericDomainService<LogFaixaCEP>(logFaixasCEPRepository, unitOfWork), ILogFaixaCEPDomainService
    {
        private readonly ILogFaixaCEPRepository _logFaixasCEPRepository = logFaixasCEPRepository ?? throw new ArgumentNullException(nameof(_repository));

       
    }
}
