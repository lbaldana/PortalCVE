using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    /// <summary>
    /// Interface para repositório de programas de cliente
    /// </summary>
    public interface IClientProgramRepository : IRepository<ClientProgram>
    {
        /// <summary>
        /// Busca todos os programas de cliente ativos
        /// </summary>
        /// <returns>Lista de programas de cliente ativos</returns>
        Task<IEnumerable<ClientProgram>> GetActiveAsync();
    }
} 