using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.Core.Interfaces
{
    public interface IGenericRepository<T,TId> where T : class
    {
        IQueryable<T> GetAll();
        Task<IEnumerable<T>> GetAllAsync(List<string>? includes = null);
        Task<T> FindByAsync(Expression<Func<T, bool>> expression, List<string>? includes = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null);
        IQueryable<T> FilterBy(Expression<Func<T, bool>> expression, List<string>? includes = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);
        /// <summary>
        ///  Pass type of filtration and the loginc of select you want to get (if you have to select spafic columns)
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="filter"></param>
        /// <param name="selector"></param>
        /// <returns></returns>
        Task<List<TResult>> GetAllProjectedAsync<TResult>( Expression<Func<T, bool>> filter = null,Expression<Func<T, TResult>> selector = null,List<string>includes=null);
        Task<List<TResult>> GetAllProjectedAsync<TResult>(Expression<Func<T, bool>> filter = null, Expression<Func<T, TResult>> selector = null, Expression<Func<T, object>>[] includes = null);

        Task<TResult> GetFirstOrDefaoultProjectedAsync<TResult>(Expression<Func<T, bool>> filter = null, Expression<Func<T, TResult>> selector = null, List<string> includes = null);

        Task<T> GetByIdAsync(TId id);
        Task<T> AddAsync(T entity);
        Task AddRangeAsync(List<T> entities);
        Task UpdateAsync(T entity);
        void UpdateRange(List<T> entities);
        Task DeleteAsync(T entity);
        Task RemoveRangeAsync(List<T> entity);
        Task<bool> SaveChangesAsync();
        void AttachRange(List<T> entities);
        void Attach(T entity);
        Task ExecuteInTransactionAsync(Func<Task> action);
        Task<bool> IsExsistAsync(Expression<Func<T, bool>> criteria);
        Task<int> GetCountAsync(Expression<Func<T, bool>> criteria, List<string>? includes = null); 
    }
}
