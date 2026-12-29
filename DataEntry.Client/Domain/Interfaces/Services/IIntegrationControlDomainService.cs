using DataEntry.Client.Domain.Entities;
using DataEntry.Integration.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    /// <summary>
    /// Interface do serviço de domínio para operações de status de cliente
    /// </summary>
    public interface IIntegrationControlDomainService : IGenericDomainService<IntegrationControl>
    {
    }
}
