using DataEntry.Client.Domain.Entities;
using DataEntry.Client.Domain.Interfaces.Repositories;
using DataEntry.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace DataEntry.Infrastructure.Repositories
{
    /// <summary>
    /// Implementação do repositório de endereços de clientes
    /// </summary>
    public class ClientAddressRepository(DataEntryDbContext context) : GenericRepository<ClientInfo>(context), IClientAddressRepository
    {
        /// <summary>
        /// Obtém o endereço de um cliente específico
        /// </summary>
        /// <param name="clientId">ID do cliente</param>
        /// <returns>Entidade de endereço ou null se não encontrado</returns>
        public async Task<ClientInfo?> GetByClientIdAsync(int clientId)
        {
            // Como o endereço está na tabela de Cliente, vamos buscar o cliente
            // e criar um objeto ClientAddress com os dados de endereço
            var client = await _context.Set<ClientInfo>()
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.ClientID == clientId);

            if (client == null)
                return null;

            // Criar um objeto ClientAddress com os dados de endereço do cliente
            return new ClientInfo
            {
                ClientID = client.ClientID, // Usar ClientID como ID do endereço
                Address = client.Address,
                City = client.City,
                State = client.State,
                PostalCode = client.PostalCode,
                CountryID = client.CountryID,
                IsActive = client.IsActive,
                CreatedDate = client.CreatedDate,
                ModifiedDate = client.ModifiedDate,
            };
        }
    }
}
