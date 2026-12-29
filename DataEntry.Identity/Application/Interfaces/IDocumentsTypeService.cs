using DataEntry.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Application.Interfaces
{
    public interface IDocumentsTypeService : IGenericApplicationService<DocumentsTypeDto>
    {
        /// <summary>
        /// Busca todos os tipos de documento ativos
        /// </summary>
        /// <returns>Lista de tipos de documento ativos</returns>
        Task<IEnumerable<DocumentsTypeDto>> GetActiveDocumentTypesAsync();

        /// <summary>
        /// Busca um tipo de documento por código
        /// </summary>
        /// <param name="code">Código do tipo de documento</param>
        /// <returns>Tipo de documento encontrado ou null</returns>
        Task<DocumentsTypeDto?> GetByCodeAsync(string code);
    }
}
