using DataEntry.Client.Application.DTOs;
using System.Threading.Tasks;

namespace DataEntry.Client.Application.Interfaces
{
    /// <summary>
    /// Interface para serviços relacionados a endereços de clientes
    /// </summary>
    public interface IAddressService
    {
        /// <summary>
        /// Obtém o endereço de um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Dados do endereço ou null se não encontrado</returns>
        Task<ClientAddressDto?> GetClientAddressAsync(int clientId);

        /// <summary>
        /// Atualiza o endereço de um cliente
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <param name="addressDto">Dados do endereço para atualizar</param>
        /// <returns>Dados do endereço após operação</returns>
        Task<ClientAddressDto> UpdateClientAddressAsync(int clientId, ClientAddressDto addressDto);
    }
}
