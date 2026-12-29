using DataEntry.Application.DTOs;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Application.Interfaces
{
    public interface IContactsTypeService : IGenericApplicationService<ContactsTypeDto>
    {
        /// <summary>
        /// Busca todos os tipos de contato ativos
        /// </summary>
        /// <returns>Lista de tipos de contato ativos</returns>
        Task<IEnumerable<ContactsTypeDto>> GetActiveContactsTypesAsync();

        /// <summary>
        /// Busca um tipo de contato por código
        /// </summary>
        /// <param name="code">Código do tipo de contato</param>
        /// <returns>Tipo de contato encontrado ou null</returns>
        Task<ContactsTypeDto?> GetByCodeAsync(string code);
    }
}
