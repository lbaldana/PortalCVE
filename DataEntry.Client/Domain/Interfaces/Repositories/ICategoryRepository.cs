using DataEntry.Client.Domain.Entities;
using DataEntry.Shared.Common.Interfaces;

namespace DataEntry.Client.Domain.Interfaces.Repositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        /// <summary>
        /// Busca todas as categorias ativas
        /// </summary>
        /// <returns>Lista de categorias ativas</returns>
        Task<IEnumerable<Category>> GetActiveCategoriesAsync();

        /// <summary>
        /// Busca categoria por descrição
        /// </summary>
        /// <param name="description">Descrição da categoria</param>
        /// <returns>Categoria ou null se não encontrada</returns>
        Task<Category?> GetByDescriptionAsync(string description);

        /// <summary>
        /// Busca categorias por termo de pesquisa (descrição)
        /// </summary>
        /// <param name="searchTerm">Termo para pesquisar</param>
        /// <returns>Lista de categorias que correspondem ao termo</returns>
        Task<IEnumerable<Category>> SearchByTermAsync(string searchTerm);

        /// <summary>
        /// Verifica se existe uma categoria com a descrição especificada
        /// </summary>
        /// <param name="description">Descrição para verificar</param>
        /// <param name="excludeId">ID para excluir da verificação (útil para updates)</param>
        /// <returns>True se a descrição já existe</returns>
        Task<bool> ExistsByDescriptionAsync(string description, int? excludeId = null);

        /// <summary>
        /// Busca categorias por IDs específicos
        /// </summary>
        /// <param name="ids">Lista de IDs das categorias</param>
        /// <returns>Lista de categorias encontradas</returns>
        Task<IEnumerable<Category>> GetByIdsAsync(IEnumerable<int> ids);
    }
} 