using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO.Responses;


namespace Identity.Provider.ApplicationServices.Interfaces
{
    public interface IBaseServices<TEntitiy,TModel,TId> where TEntitiy : class
        where TModel : class
    {
        Task<ServiceResponse<IEnumerable<TModel>>> GetAllAsync();
        Task<ServiceResponse<IEnumerable<TModel>>> GetAllAsync(List<string> includes);
        Task<ServiceResponse<TModel>> GetByIdAsync(TId id);
       // Task<ServiceResponse<TModel>> GetByIdAsync(TId id,List<string>includes);
        Task<ServiceResponse<TModel>> AddAsync(TModel model);
        Task<ServiceResponse<TModel>> AddRangeAsync(TModel model);
        Task<ServiceResponse<TModel>> UpdateAsync(TModel model);
        Task<ServiceResponse<TEntitiy>> DelteAsync(TId id);
        Task<ServiceResponse<IEnumerable<TModel>>> FilterByAsync(Expression<Func<TEntitiy, bool>> criteria, List<string>? includes);
        Task ExecuteInTransactionAsync(Func<Task> action);
        Task<TEntitiy> FirstOrDefaultEntityAsync(Expression<Func<TEntitiy, bool>> criteria, List<string>? includes=null);
        Task<TModel> FirstOrDefaultModelAsync(Expression<Func<TEntitiy, bool>> criteria, List<string>? includes=null); // to get the dto

    }
}
