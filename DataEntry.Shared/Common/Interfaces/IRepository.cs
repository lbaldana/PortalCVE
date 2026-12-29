using System.Linq.Expressions;

namespace DataEntry.Shared.Common.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);

        Task<T> GetByIdAsync(long id);
        Task<IEnumerable<T>> GetAllAsync(int take);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> GetListAsync(Expression<Func<T, bool>>? filter = null);
        Task<IEnumerable<T>> GetListAsync(Expression<Func<T, bool>>? filter, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy);
        Task<IEnumerable<T>> GetListAsync(Expression<Func<T, bool>>? filter = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, int? skip = null, int? take = null, params Expression<Func<T, object>>[] includes);

        Task<T> GetByIdAsyncWithRelationship(int id, params string[] includes);

        Task<List<T>> GetAllWithRelationship(Expression<Func<T, bool>> predicate = null, params string[] includes);

        Task<T> AddAsync(T entity);
        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        
    }
}
