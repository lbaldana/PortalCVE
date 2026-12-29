using AutoMapper;
using DataEntry.Shared.Common.Interfaces;
using System;
using System.Linq.Expressions;

namespace DataEntry.Shared.Common.Services
{

    public class ExpressionConverter<TSource, TDestination> : ExpressionVisitor
    {

        private readonly ParameterExpression _parameter;

        public ExpressionConverter(ParameterExpression parameter)
        {
            _parameter = parameter;
        }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            return _parameter;
        }

        protected override Expression VisitMember(MemberExpression node)
        {
            if (node.Member.DeclaringType == typeof(TSource))
            {
                var toMember = typeof(TDestination).GetMember(node.Member.Name).First();
                return Expression.MakeMemberAccess(Visit(node.Expression), toMember);
            }
            return base.VisitMember(node);
        }

        public static Expression<Func<TDestination, bool>> Convert(Expression<Func<TSource, bool>> source)
        {
            if (source == null)
                return null;

            var parameter = Expression.Parameter(typeof(TDestination), source.Parameters[0].Name);
            var body = new ExpressionConverter<TSource, TDestination>(parameter).Visit(source.Body);
            return Expression.Lambda<Func<TDestination, bool>>(body, parameter);
        }
    }

    /// <summary>
    /// Serviço genérico para Application Layer - SIMPLES e DIRETO
    /// </summary>
    public abstract class GenericApplicationService<TEntity, TDto, TDomainService> : IGenericApplicationService<TDto>
        where TEntity : class
        where TDto : class
        where TDomainService : IGenericDomainService<TEntity>
    {
        protected readonly TDomainService _domainService;
        protected readonly IMapper _mapper;

        protected GenericApplicationService(TDomainService domainService, IMapper mapper)
        {
            _domainService = domainService;
            _mapper = mapper;
        }

        public virtual async Task<TDto> GetByIdAsync(int id)
        {
            var entity = await _domainService.GetByIdAsync(id);
            return _mapper.Map<TDto>(entity);
        }

        public virtual async Task<TDto> GetByIdAsync(long id)
        {
            var entity = await _domainService.GetByIdAsync(id);
            return _mapper.Map<TDto>(entity);
        }




        public virtual async Task<IEnumerable<TDto>> GetAllAsync(int take)
        {
            var entities = await _domainService.GetAllAsync(take);
            return _mapper.Map<IEnumerable<TDto>>(entities);
        }

        public virtual async Task<IEnumerable<TDto>> GetAllAsync()
        {
            var entities = await _domainService.GetAllAsync();
            return _mapper.Map<IEnumerable<TDto>>(entities);
        }

        public virtual async Task<TDto> AddAsync(TDto dto)
        {
            var entity = _mapper.Map<TEntity>(dto);
            var result = await _domainService.AddAsync(entity);
            return _mapper.Map<TDto>(result);
        }

        public virtual async Task<IEnumerable<TDto>> AddRangeAsync(IEnumerable<TDto> dto)
        {
            var entity = _mapper.Map<List<TEntity>>(dto);
            var result = await _domainService.AddRangeAsync(entity);
            return _mapper.Map<IEnumerable<TDto>>(result);
        }

        public virtual async Task UpdateAsync(TDto dto)
        {
            var entity = _mapper.Map<TEntity>(dto);
            await _domainService.UpdateAsync(entity);
        }

        public virtual async Task DeleteAsync(int id)
        {
            await _domainService.DeleteAsync(id);
        }

        public virtual async Task<bool> ExistsAsync(int id)
        {
            return await _domainService.ExistsAsync(id);
        }


        public virtual async Task<TDto> GetByIdAsyncWithRelationship(int id, string[] inclues)
        {
            var entity = await _domainService.GetByIdAsyncWithRelationship(id, inclues);
            return _mapper.Map<TDto>(entity);
        }

        public virtual async Task<IEnumerable<TDto>> GetAllWithRelationship(Expression<Func<TDto, bool>> predicate = null, params string[] includes)
        {
            var entityPredicate = ExpressionConverter<TDto, TEntity>.Convert(predicate);
            IEnumerable<TEntity> entities = await _domainService.GetAllWithRelationship(entityPredicate, includes);
            return _mapper.Map<IEnumerable<TDto>>(entities);

        }


        public async Task<IEnumerable<TDto>> GetListAsync(Expression<Func<TDto, bool>>? filter = null)
        {
            var entityPredicate = ExpressionConverter<TDto, TEntity>.Convert(filter);
            var result = await _domainService.GetListAsync(entityPredicate);
            return _mapper.Map<IEnumerable<TDto>>(result);

        }
    }
}