using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IBCKMigradosRepository : IRepository<BCKMigrados>
    {
        /// <summary>
        /// Busca BCK Migrados por número do documento
        /// </summary>
        /// <param name="documentNumber">número do documento</param>
        /// <returns>BCK Migrados ou null se não existir</returns>
        Task<IEnumerable<BCKMigrados?>> GetByDocumentNumberAsync(string documentNumber);
    }
}
