using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface IOrganizationTypeRepository : IRepository<OrganizationType>
    {
        /// <summary>
        /// Busca todos os tipos de organização ativos
        /// </summary>
        /// <returns>Lista de tipos de organização ativos</returns>
        Task<IEnumerable<OrganizationType>> GetActiveOrganizationTypesAsync();

        /// <summary>
        /// Busca tipo de organização por código
        /// </summary>
        /// <param name="code">Código do tipo de organização</param>
        /// <returns>Tipo de organização ou null se não encontrado</returns>
        Task<OrganizationType?> GetByCodeAsync(string code);

        /// <summary>
        /// Busca tipos de organização por termo de pesquisa (nome ou código)
        /// </summary>
        /// <param name="searchTerm">Termo para pesquisar</param>
        /// <returns>Lista de tipos que correspondem ao termo</returns>
        Task<IEnumerable<OrganizationType>> SearchByTermAsync(string searchTerm);

        /// <summary>
        /// Verifica se existe um tipo de organização com o código especificado
        /// </summary>
        /// <param name="code">Código para verificar</param>
        /// <param name="excludeId">ID para excluir da verificação (útil para updates)</param>
        /// <returns>True se o código já existe</returns>
        Task<bool> ExistsByCodeAsync(string code, int? excludeId = null);
    }
} 