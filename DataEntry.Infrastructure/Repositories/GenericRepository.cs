using DataEntry.Infrastructure.Persistence.Contexts;
using DataEntry.Shared.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System.Collections;
using System.Linq;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DataEntry.Infrastructure.Repositories
{
    public class GenericRepository<T> : IRepository<T> where T : class
    {
        protected readonly DataEntryDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(DataEntryDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return (await _dbSet.FindAsync(id))!;
        }

        public async Task<T> GetByIdAsync(long id)
        {
            return (await _dbSet.FindAsync(id))!;
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }


        public async Task<IEnumerable<T>> GetAllAsync(int take)
        {
            IQueryable<T> query = _dbSet;
            
            return await query.Take(take).ToListAsync();
        }

        public async Task<IEnumerable<T>> GetListAsync(Expression<Func<T, bool>>? filter = null)
        {
            IQueryable<T> query = _dbSet.AsNoTracking();

            if (filter != null)
                query = query.Where(filter);

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<T>> GetListAsync(Expression<Func<T, bool>>? filter, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy)
        {
            IQueryable<T> query = _dbSet;

            if (filter != null)
                query = query.Where(filter);

            if (orderBy != null)
                query = orderBy(query);

            return await query.ToListAsync();
        }


        public async Task<IEnumerable<T>> GetListAsync(Expression<Func<T, bool>>? filter = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, int? skip = null, int? take = null, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _dbSet;

            // 🔹 WHERE
            if (filter != null)
                query = query.Where(filter);

            // 🔹 INCLUDE (relacionamentos)
            if (includes != null)
            {
                foreach (var include in includes)
                    query = query.Include(include);
            }

            // 🔹 ORDER BY
            if (orderBy != null)
                query = orderBy(query);

            // 🔹 PAGINAÇÃO
            if (skip.HasValue)
                query = query.Skip(skip.Value);

            if (take.HasValue)
                query = query.Take(take.Value);

            // 🔹 EXECUTA e retorna
            return await query.ToListAsync();
        }


        //public virtual async Task<T> GetByIdAsyncWithRelationship(int id, params string[] includes)
        //{
        //    IQueryable<T> query = _dbSet;

        //    // Aplica os includes dinamicamente
        //    if (includes != null && includes.Any())
        //    {
        //        foreach (var include in includes)
        //        {
        //            query = query.Include(include);
        //        }
        //    }

        //    // Busca pelo ID
        //    return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
        //}

        public virtual async Task<T> GetByIdAsyncWithRelationship(int id, params string[] includes)
        {
            // Busca entidade principal
            var entity = await _dbSet.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
            if (entity == null)
                return null;

            var context = _dbSet.GetService<ICurrentDbContext>().Context;

            if (includes == null || !includes.Any())
                return entity;

            foreach (var include in includes)
            {
                var property = typeof(T).GetProperty(include);
                if (property == null)
                    continue;

                var propertyType = property.PropertyType;

                // Se for coleção -> carrega normalmente
                bool isCollection = typeof(System.Collections.IEnumerable).IsAssignableFrom(propertyType)
                                    && propertyType != typeof(string);

                if (isCollection)
                {
                    await context.Entry(entity).Collection(include).LoadAsync();
                    continue;
                }

                // === Se for referência ===
                var relatedType = propertyType;

                // Descobre a FK esperada (ex: OpportunityId)
                var fkName = typeof(T).Name + "Id";
                var fkProperty = relatedType.GetProperty(fkName);

                if (fkProperty == null)
                {
                    fkProperty = relatedType
                        .GetProperties()
                        .FirstOrDefault(p => p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase)
                                          && p.Name.StartsWith(typeof(T).Name, StringComparison.OrdinalIgnoreCase));
                }

                if (fkProperty == null)
                    continue; // não achou FK, pula

                // Obtém dinamicamente o DbSet da entidade relacionada
                var setMethod = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)
                                                 .MakeGenericMethod(relatedType);
                var relatedQueryable = (IQueryable)setMethod.Invoke(context, null);

                // Converte o IQueryable para IEnumerable<object> de forma segura
                var relatedList = relatedQueryable.Cast<object>().ToList();

                // Filtra os registros relacionados (r.FK == entity.Id)
                var relatedItems = relatedList
                    .Where(r =>
                    {
                        var value = fkProperty.GetValue(r);
                        return value != null && Convert.ToInt32(value) == id;
                    })
                    .OrderByDescending(r => (int)r.GetType().GetProperty("Id").GetValue(r))
                    .ToList();

                var lastItem = relatedItems.FirstOrDefault();
                if (lastItem != null)
                {
                    property.SetValue(entity, lastItem);
                }
            }

            return entity;
        }



        public virtual async Task<List<T>> GetAllWithRelationship(
    Expression<Func<T, bool>> predicate = null,
    params string[] includes)
        {
            var query = _dbSet.AsQueryable();

            // Se houver filtro, aplica
            if (predicate != null)
                query = query.Where(predicate);

            // Busca entidades principais
            var entities = await query.ToListAsync();
            if (entities == null || !entities.Any())
                return new List<T>();

            var context = _dbSet.GetService<ICurrentDbContext>().Context;

            // Se não há includes, retorna direto
            if (includes == null || !includes.Any())
                return entities;

            foreach (var entity in entities)
            {
                foreach (var include in includes)
                {
                    var property = typeof(T).GetProperty(include);
                    if (property == null)
                        continue;

                    var propertyType = property.PropertyType;

                    bool isCollection = typeof(System.Collections.IEnumerable).IsAssignableFrom(propertyType)
                                        && propertyType != typeof(string);

                    // === Se for coleção ===
                    if (isCollection)
                    {
                        await context.Entry(entity).Collection(include).LoadAsync();
                        continue;
                    }

                    // === Se for referência ===
                    var relatedType = propertyType;

                    var fkName = typeof(T).Name + "Id";
                    var fkProperty = relatedType.GetProperty(fkName);

                    if (fkProperty == null)
                    {
                        fkProperty = relatedType
                            .GetProperties()
                            .FirstOrDefault(p => p.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase)
                                              && p.Name.StartsWith(typeof(T).Name, StringComparison.OrdinalIgnoreCase));
                    }

                    if (fkProperty == null)
                        continue;

                    // Obtém dinamicamente o DbSet da entidade relacionada
                    var setMethod = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)
                                                     .MakeGenericMethod(relatedType);
                    var relatedQueryable = (IQueryable)setMethod.Invoke(context, null);

                    // Converte para lista de objetos
                    var relatedList = relatedQueryable.Cast<object>().ToList();

                    // Busca o valor do Id da entidade principal
                    var entityId = (int)typeof(T).GetProperty("Id").GetValue(entity);

                    // Filtra os registros relacionados
                    var relatedItems = relatedList
                        .Where(r =>
                        {
                            var value = fkProperty.GetValue(r);
                            return value != null && Convert.ToInt32(value) == entityId;
                        })
                        .OrderByDescending(r => (int)r.GetType().GetProperty("Id").GetValue(r))
                        .ToList();

                    var lastItem = relatedItems.FirstOrDefault();
                    if (lastItem != null)
                    {
                        property.SetValue(entity, lastItem);
                    }
                }
            }

            return entities;
        }



        public async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public async Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
            return entities;
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }


        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            return entity != null;
        }
    }
}
