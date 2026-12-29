using DataEntry.Identity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Interfaces.Services
{
    public interface IDocumentsTypeDomainService : IGenericDomainService<DocumentsType>
    {
        /// <summary>
        /// Busca todos os tipos de documento ativos
        /// </summary>
        /// <returns>Lista de tipos de documento ativos</returns>
        Task<IEnumerable<DocumentsType>> GetActiveDocumentTypesAsync();

        /// <summary>
        /// Busca um tipo de documento por código
        /// </summary>
        /// <param name="code">Código do tipo de documento</param>
        /// <returns>Tipo de documento encontrado ou null</returns>
        Task<DocumentsType?> GetByCodeAsync(string code);
    }
}
