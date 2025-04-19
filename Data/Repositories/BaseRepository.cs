using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq.Expressions;
using Domain.CommonModels;
using Data.Contexts;

namespace Data.Repositories
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        Task<RepositoryResult<TEntity>> GetAsync(Expression<Func<TEntity, bool>> predicate, params Expression<Func<TEntity, object>>[] includes);
        Task<RepositoryResult<IEnumerable<TEntity>>> GetAllAsync(
    Expression<Func<TEntity, bool>>? where = null,
    Expression<Func<TEntity, object>>? sortBy = null,
    bool orderByDescending = false,
    params Expression<Func<TEntity, object>>[] includes);

        Task<RepositoryResult<bool>> AddAsync(TEntity entity);
        Task<RepositoryResult<bool>> UpdateAsync(TEntity entity);
        Task<RepositoryResult<bool>> DeleteAsync(TEntity entity);
        Task<RepositoryResult<bool>> DeleteByIdAsync(string id);
    }

    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        protected readonly DataContext _context;
        protected readonly DbSet<TEntity> _table;

        public BaseRepository(DataContext context)
        {
            _context = context;
            _table = context.Set<TEntity>();
        }

        public virtual async Task<RepositoryResult<TEntity>> GetAsync(
          Expression<Func<TEntity, bool>> where,
          params Expression<Func<TEntity, object>>[] includes)
        {
            IQueryable<TEntity> query = _table;

            if (includes.Length > 0)
                query = includes.Aggregate(query, (current, include) => current.Include(include));

            var entity = await query.FirstOrDefaultAsync(where);

            if (entity == null)
            {
                return new RepositoryResult<TEntity>
                {
                    Succeeded = false,
                    StatusCode = 404,
                    Error = "Entity not found."
                };
            }

            return new RepositoryResult<TEntity>
            {
                Succeeded = true,
                StatusCode = 200,
                Result = entity
            };
        }
        public virtual async Task<RepositoryResult<IEnumerable<TEntity>>> GetAllAsync(
            Expression<Func<TEntity, bool>>? where = null,
            Expression<Func<TEntity, object>>? sortBy = null,
            bool orderByDescending = false,
            params Expression<Func<TEntity, object>>[] includes)
        {
            try
            {
                IQueryable<TEntity> query = _table;

                if (where != null)
                    query = query.Where(where);

                if (includes.Any())
                {
                    foreach (var include in includes)
                    {
                        query = query.Include(include);
                    }
                }

                if (sortBy != null)
                    query = orderByDescending ? query.OrderByDescending(sortBy) : query.OrderBy(sortBy);

                var result = await query.ToListAsync();
                return new RepositoryResult<IEnumerable<TEntity>>
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Result = result
                };
            }
            catch (Exception ex)
            {
                return new RepositoryResult<IEnumerable<TEntity>>
                {
                    Succeeded = false,
                    StatusCode = 500,
                    Error = ex.Message
                };
            }
        }


        public virtual async Task<RepositoryResult<bool>> AddAsync(TEntity entity)
        {
            try
            {
                _table.Add(entity);
                await _context.SaveChangesAsync();
                return RepositoryResult<bool>.Success(true, 201);
            }
            catch (Exception ex)
            {
                return RepositoryResult<bool>.Fail(500, ex.Message);
            }
        }


        public virtual async Task<RepositoryResult<bool>> UpdateAsync(TEntity entity)
        {
            try
            {
                _table.Update(entity);
                await _context.SaveChangesAsync();
                return RepositoryResult<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                return RepositoryResult<bool>.Fail(500, ex.Message);
            }
        }
        public virtual async Task<RepositoryResult<bool>> DeleteByIdAsync(string id)
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);
            if (entity == null)
            {
                return new RepositoryResult<bool>
                {
                    Succeeded = false,
                    StatusCode = 404,
                    Error = $"Entity with id '{id}' not found."
                };
            }

            _context.Set<TEntity>().Remove(entity);
            await _context.SaveChangesAsync();

            return new RepositoryResult<bool>
            {
                Succeeded = true,
                StatusCode = 200,
                Result = true
            };
        }


        public virtual async Task<RepositoryResult<bool>> DeleteAsync(TEntity entity)
        {
            try
            {
                _table.Remove(entity);
                await _context.SaveChangesAsync();
                return RepositoryResult<bool>.Success(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                return RepositoryResult<bool>.Fail(500, ex.Message);
            }
        }

    }
}