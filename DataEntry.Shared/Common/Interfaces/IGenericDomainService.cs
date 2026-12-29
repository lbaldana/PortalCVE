using System.Linq.Expressions;
using System.Threading.Tasks;

namespace DataEntry.Shared.Common.Interfaces
{
    public interface IGenericDomainService<TEntity> where TEntity : class
    {
        Task<TEntity> GetByIdAsync(int id);

        Task<TEntity> GetByIdAsync(long id);

        Task<IEnumerable<TEntity>> GetAllAsync(int take);
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity> AddAsync(TEntity entity);
        Task UpdateAsync(TEntity entity);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entity);



        Task<TEntity> GetByIdAsyncWithRelationship(int id, string[] inclues);
        Task<IEnumerable<TEntity>> GetAllWithRelationship(Expression<Func<TEntity, bool>> predicate, string[] includes);
        Task<IEnumerable<TEntity>> GetListAsync(Expression<Func<TEntity, bool>>? filter);
        
    }
}