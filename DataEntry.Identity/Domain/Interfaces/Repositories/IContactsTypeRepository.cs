using DataEntry.Identity.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Identity.Domain.Interfaces.Repositories
{
    public interface IContactsTypeRepository : IRepository<ContactsType>
    {
        /// <summary>
        /// Busca todos os tipos de contato ativos
        /// </summary>
        /// <returns>Lista de tipos de contato ativos</returns>
        Task<IEnumerable<ContactsType>> GetActiveContactsTypesAsync();

        /// <summary>
        /// Busca um tipo de contato por código
        /// </summary>
        /// <param name="code">Código do tipo de contato</param>
        /// <returns>Tipo de contato encontrado ou null</returns>
        Task<ContactsType?> GetByCodeAsync(string code);
    }
}
