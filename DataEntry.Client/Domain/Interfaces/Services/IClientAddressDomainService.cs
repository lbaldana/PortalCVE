using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Services
{
    /// <summary>
    /// Interface para serviços de domínio relacionados a endereços de clientes
    /// </summary>
    public interface IClientAddressDomainService : IGenericDomainService<ClientInfo>
    {
        /// <summary>
        /// Valida se os dados de endereço são válidos
        /// </summary>
        /// <param name="address">Entidade de endereço para validar</param>
        /// <returns>True se válido, false caso contrário</returns>
        bool ValidateAddress(ClientInfo address);

        /// <summary>
        /// Verifica se o CEP é válido
        /// </summary>
        /// <param name="postalCode">CEP para validar</param>
        /// <returns>True se válido, false caso contrário</returns>
        bool ValidatePostalCode(string postalCode);

        /// <summary>
        /// Verifica se o estado/UF é válido
        /// </summary>
        /// <param name="state">Estado para validar</param>
        /// <returns>True se válido, false caso contrário</returns>
        bool ValidateState(string state);

        /// <summary>
        /// Atualiza o endereço de um cliente
        /// </summary>
        /// <param name="address">Entidade de endereço para atualizar</param>
        /// <returns>Entidade de endereço atualizada</returns>
        new Task<ClientInfo> UpdateAsync(ClientInfo address);
    }
}
