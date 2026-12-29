using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Services;
using DataEntry.Shared.Common.Interfaces;
using DataEntry.Shared.Common.Services;

namespace DataEntry.Client.Domain.Services
{
    /// <summary>
    /// Implementação do serviço de domínio para endereços de clientes
    /// </summary>
    public class ClientAddressDomainService(IRepository<ClientInfo> repository, IUnitOfWork unitOfWork) : GenericDomainService<ClientInfo>(repository, unitOfWork), IClientAddressDomainService
    {
        /// <summary>
        /// Valida se os dados de endereço são válidos
        /// </summary>
        /// <param name="address">Entidade de endereço para validar</param>
        /// <returns>True se válido, false caso contrário</returns>
        public bool ValidateAddress(ClientInfo address)
        {
            if (address == null)
                return false;

            // Validar se pelo menos um campo de endereço está preenchido
            var hasAddress = !string.IsNullOrWhiteSpace(address.Address);
            var hasCity = !string.IsNullOrWhiteSpace(address.City);
            var hasState = !string.IsNullOrWhiteSpace(address.State);
            var hasPostalCode = !string.IsNullOrWhiteSpace(address.PostalCode);

            // Pelo menos cidade e estado devem estar preenchidos
            return hasCity && hasState;
        }

        /// <summary>
        /// Verifica se o CEP é válido
        /// </summary>
        /// <param name="postalCode">CEP para validar</param>
        /// <returns>True se válido, false caso contrário</returns>
        public bool ValidatePostalCode(string postalCode)
        {
            if (string.IsNullOrWhiteSpace(postalCode))
                return false;

            // Remover caracteres não numéricos
            var cleanPostalCode = System.Text.RegularExpressions.Regex.Replace(postalCode, @"\D", "");

            // CEP brasileiro deve ter 8 dígitos
            return cleanPostalCode.Length == 8;
        }

        /// <summary>
        /// Verifica se o estado/UF é válido
        /// </summary>
        /// <param name="state">Estado para validar</param>
        /// <returns>True se válido, false caso contrário</returns>
        public bool ValidateState(string state)
        {
            if (string.IsNullOrWhiteSpace(state))
                return false;

            // Lista de UFs válidas do Brasil
            var validStates = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA",
                "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN",
                "RS", "RO", "RR", "SC", "SP", "SE", "TO"
            };

            return validStates.Contains(state.Trim().ToUpper());
        }

        public override async Task<ClientInfo> UpdateAsync(ClientInfo address)
        {
            await _repository.UpdateAsync(address);
            return address;
        }   

    }
}
