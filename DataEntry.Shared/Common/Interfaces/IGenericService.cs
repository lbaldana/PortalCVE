using System.Linq.Expressions;

namespace DataEntry.Shared.Common.Interfaces
{
    public interface IGenericService<TDto> where TDto : class
    {
        Task<TDto> GetByIdAsync(int id);

        Task<IEnumerable<TDto>> GetAllAsync(int take);
        Task<IEnumerable<TDto>> GetAllAsync();
        Task<TDto> AddAsync(TDto dto);
        Task UpdateAsync(TDto dto);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);


        Task<IEnumerable<TDto>> GetListAsync(
              Expression<Func<TDto, bool>>? filter = null,
              Func<IQueryable<TDto>, IOrderedQueryable<TDto>>? orderBy = null,
              int? skip = null,
              int? take = null,
              params Expression<Func<TDto, object>>[] includes);

    }
}