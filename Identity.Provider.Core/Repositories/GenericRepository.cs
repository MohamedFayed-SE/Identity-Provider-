using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Contexts;
using Identity.Provider.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Identity.Provider.Core.Repositories
{
    public class GenericRepository<T,TId> : IGenericRepository<T,TId> where T : class
    {
        private readonly IdentityValuDbContext _context;

        public GenericRepository(IdentityValuDbContext context)
        {
            _context = context;
        }
        public IQueryable<T> GetAll()
        {

            return _context
                 .Set<T>()
                 .AsNoTracking()
                 .AsQueryable();
        }
        public async Task<IEnumerable<T>> GetAllAsync(List<string>? includes = null)
        {
            var query = _context.Set<T>().AsQueryable();
            if (includes is not null)
            {
                foreach (var item in includes)
                {
                    query = query.Include(item);
                }
            }
            return await query.AsNoTracking().ToListAsync();
        }
        public virtual async Task<T> GetByIdAsync(TId id)
        {
            return await _context.Set<T>().FindAsync(id);
        }
        public async Task<T> AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            return entity;
        }
        public async Task UpdateAsync(T entity) => _context.Entry(entity).State = EntityState.Modified;

        public async Task DeleteAsync(T entity) => _context.Set<T>().Remove(entity);
        
        public async Task<bool> SaveChangesAsync()
        {
            int result = await _context.SaveChangesAsync();
            return result >= 0;
        }
        public async Task RemoveRangeAsync(List<T> entities)
            => _context.Set<T>().RemoveRange(entities);
        public void Attach(T entity)
            => _context.Set<T>().Attach(entity);
        public void AttachRange(List<T> entities)
            => _context.Set<T>().AttachRange(entities);
        public async Task AddRangeAsync(List<T> entities)
            => await _context.Set<T>().AddRangeAsync(entities);
        /// <summary>
        ///  Get First Or FirstOrDefaultAsync By Any Unique column 
        /// </summary>
        /// <param name="expression"></param>
        /// <returns></returns>
        public async Task<T> FindByAsync(Expression<Func<T, bool>> expression, List<string>? includes = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null)
        {
            IQueryable<T> query = _context.Set<T>();
            if (includes is not null)
            {
                foreach (var include in includes)
                    query = query.Include(include);
            }
            if(orderBy is not null)
                    query = orderBy(query);

            return await query.FirstOrDefaultAsync(expression);
        }

        public IQueryable<T> FilterBy(Expression<Func<T, bool>> expression, List<string>? includes = null , Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
        {
            IQueryable<T> query = _context.Set<T>();
            if (includes is not null)
            {
                foreach (var include in includes)
                    query = query.Include(include);
            }
            if(orderBy is not null)
                query = orderBy(query);
            return query.Where(expression).AsNoTracking();
        }

        public async Task<List<TResult>> GetAllProjectedAsync<TResult>(Expression<Func<T, bool>> filter = null, Expression<Func<T, TResult>> selector = null,List<string> includes=null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (filter != null)
                query = query.Where(filter);

            if (includes is not null)
            {
                foreach (var include in includes)
                    query = query.Include(include);
            }

            return await query.AsNoTracking().Select(selector).ToListAsync();
        }

        public async Task ExecuteInTransactionAsync(Func<Task> action)
        {
            // Begin a transaction
            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // Execute the custom logic in the transaction scope
                    await action();

                    // Commit the transaction if everything is successful
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    // Rollback the transaction if any exception occurs
                    await transaction.RollbackAsync();
                    throw;  // Re-throw the exception after rolling back
                }
            }
        }

        public async Task<bool> IsExsistAsync(Expression<Func<T,bool>> criteria)
        {
            var query=_context.Set<T>();
           return await query.AnyAsync(criteria);

        }

        public async Task<TResult> GetFirstOrDefaoultProjectedAsync<TResult>(Expression<Func<T, bool>> filter = null, Expression<Func<T, TResult>> selector = null, List<string> includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (filter != null)
                query = query.Where(filter);

            if (includes is not null)
            {
                foreach (var include in includes)
                    query = query.Include(include);
            }

            return await query.AsNoTracking().Select(selector).FirstOrDefaultAsync();
        }

        public async Task<List<TResult>> GetAllProjectedAsync<TResult>(Expression<Func<T, bool>> filter = null, Expression<Func<T, TResult>> selector = null, Expression<Func<T, object>>[] includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if (filter != null)
                query = query.Where(filter);
            foreach (var include in includes)
            {
                query.Include(include);
            };
          


            return await query.AsNoTracking().Select(selector).ToListAsync();
        }

        public async Task<int> GetCountAsync(Expression<Func<T, bool>> criteria, List<string>? includes = null)
        {
            IQueryable<T> query = _context.Set<T>();

            if(includes !=null)
            foreach (var include in includes)
            {
                query.Include(include);
            };
            return await query.AsNoTracking().Where(criteria).CountAsync();
        }

        public void UpdateRange(List<T> entities)
        {
            _context.Set<T>().UpdateRange(entities);
        }
    }
}
