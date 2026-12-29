using DataEntry.Shared.Common.Interfaces;
using System.Linq.Expressions;

namespace DataEntry.Shared.Common.Services
{
    /// <summary>
    /// Serviço genérico para Domain Layer - SIMPLES e DIRETO
    /// </summary>
    public abstract class GenericDomainService<TEntity> where TEntity : class
    {
        protected readonly IRepository<TEntity> _repository;
        protected readonly IUnitOfWork _unitOfWork;

        public GenericDomainService(IRepository<TEntity> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public virtual async Task<TEntity> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }


        public virtual async Task<TEntity> GetByIdAsync(long id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public virtual async Task<IEnumerable<TEntity>> GetAllAsync(int take)
        {
            return await _repository.GetAllAsync(take);
        }

        public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public virtual async Task<TEntity> AddAsync(TEntity entity)
        {
            var result = await _repository.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public virtual async Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities)
        {
            var result = await _repository.AddRangeAsync(entities);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public virtual async Task UpdateAsync(TEntity entity)
        {
            await _repository.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public virtual async Task<bool> ExistsAsync(int id)
        {
            return await _repository.ExistsAsync(id);
        }



        public virtual async Task<IEnumerable<TEntity>> GetAllWithRelationship(Expression<Func<TEntity, bool>> predicate, string[] includes)
        {
            return await _repository.GetAllWithRelationship(predicate, includes);
        }

        public virtual async Task<TEntity> GetByIdAsyncWithRelationship(int id, string[] inclues)
        {
            return  await _repository.GetByIdAsyncWithRelationship(id, inclues);
            
        }

        public virtual async Task<IEnumerable<TEntity>> GetListAsync(Expression<Func<TEntity, bool>>? filter = null)
        {
            return await _repository.GetListAsync(filter);
        }


    }
}