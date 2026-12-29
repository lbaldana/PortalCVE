using AutoMapper;
using DataEntry.Client.Application.DTOs;
using DataEntry.Client.Application.Interfaces;
using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Client.Application.Services
{
    /// <summary>
    /// Implementação do serviço de endereços de clientes
    /// </summary>
    public class AddressService : GenericApplicationService<ClientInfo, ClientAddressDto, IClientAddressDomainService>, IAddressService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public AddressService(
            IClientAddressDomainService domainService,
            IUnitOfWork unitOfWork,
            IMapper mapper) : base(domainService, mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        /// <summary>
        /// Obtém o endereço de um cliente específico
        /// </summary>
        public async Task<ClientAddressDto?> GetClientAddressAsync(int clientId)
        {
            try
            {
                var client = await _domainService.GetByIdAsync(clientId);
                
                if (client == null)
                    return null;

                return _mapper.Map<ClientAddressDto>(client);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Erro ao buscar endereço do cliente {clientId}", ex);
            }
        }

        /// <summary>
        /// Atualiza o endereço de um cliente
        /// </summary>
        public async Task<ClientAddressDto> UpdateClientAddressAsync(int clientId, ClientAddressDto addressDto)
        {
            try
            {
                // Verificar se o cliente existe
                var client = await _domainService.GetByIdAsync(clientId) ?? throw new ApplicationException($"Cliente com ID {clientId} não encontrado");

                // Atualizar os campos de endereço do cliente usando AutoMapper
                _mapper.Map(addressDto, client);

                await _domainService.UpdateAsync(client);
                await _unitOfWork.SaveChangesAsync();

                return _mapper.Map<ClientAddressDto>(client);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Erro ao atualizar endereço para cliente {clientId}", ex);
            }
        }
    }
}
