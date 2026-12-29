using System.Linq.Expressions;

namespace DataEntry.Shared.Common.Interfaces
{
    /// <summary>
    /// Interface genérica para Application Services
    /// Trabalha com DTOs (contratos externos)
    /// </summary>
    public interface IGenericApplicationService<TDto> where TDto : class
    {
        Task<IEnumerable<TDto>> GetListAsync(Expression<Func<TDto, bool>>? filter = null);

        Task<TDto> GetByIdAsync(int id);

        Task<TDto> GetByIdAsync(long id);

        Task<IEnumerable<TDto>> GetAllAsync();
        Task<IEnumerable<TDto>> GetAllAsync(int take);
        Task<TDto> AddAsync(TDto dto);

        Task<IEnumerable<TDto>> GetAllWithRelationship(Expression<Func<TDto, bool>> predicate = null, params string[] includes);
        Task<TDto> GetByIdAsyncWithRelationship(int id, string[] inclues);

        Task<IEnumerable<TDto>> AddRangeAsync(IEnumerable<TDto>  dto);
        Task UpdateAsync(TDto dto);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

      

    }
}