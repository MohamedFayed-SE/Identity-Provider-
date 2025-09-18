using AutoMapper;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Identity.Provider.ApplicationServices.Services
{
    public class BaseService<TEntity, TModel, TId> : IBaseServices<TEntity, TModel, TId> where TEntity : class, new()

        where TModel : class, new()
    {
        private readonly IGenericRepository<TEntity,TId> _genericRepo;
        private readonly IMapper _mapper;

        public BaseService(IGenericRepository<TEntity,TId> configurationService, IMapper mapper)
        {
            _genericRepo = configurationService;
            _mapper = mapper;
        }

        public virtual async Task<ServiceResponse<TModel>> AddAsync(TModel model)
        {
            try
            {
                var x = _mapper.Map<TEntity>(model);
                var resut = await _genericRepo.AddAsync(x);
                await _genericRepo.SaveChangesAsync();
                return new ServiceResponse<TModel>(_mapper.Map<TModel>(resut));
            } catch (Exception ex)
            {
                throw new Exception(ex.Message,ex.InnerException);
            }
           

          
        }
        public virtual async Task<ServiceResponse<TModel>> AddRangeAsync(TModel model)
        {
            try
            {
                var entities = _mapper.Map<List<TEntity>>(model);
                 await _genericRepo.AddRangeAsync(entities);
                await _genericRepo.SaveChangesAsync();
                return new ServiceResponse<TModel>(model);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }



        }

        public virtual async Task<ServiceResponse<TEntity>> DelteAsync(TId Id)
        {
            var entity = await _genericRepo.GetByIdAsync(Id);
            if (entity == null)
                return new NotFoundServiceResponse<TEntity>("Invalid Id");
            await _genericRepo.DeleteAsync(entity);
            await _genericRepo.SaveChangesAsync();
            return new ServiceResponse<TEntity>(entity);
        }

        public virtual async Task<ServiceResponse<IEnumerable<TModel>>> GetAllAsync()
        {
            //  var result = _mapper.Map<IEnumerable<TModel>>(await _genericRepo.GetAll().ToListAsync());
            var result = _mapper.Map<IEnumerable<TModel>>(await _genericRepo.GetAll().ToListAsync());
            return new ServiceResponse<IEnumerable<TModel>>(result);
        }
        public virtual async Task<ServiceResponse<IEnumerable<TModel>>> GetAllAsync(List<string> includes)
        {
            //  var result = _mapper.Map<IEnumerable<TModel>>(await _genericRepo.GetAll().ToListAsync());
            var result = _mapper.Map<IEnumerable<TModel>>(await _genericRepo.GetAllAsync(includes));
            return new ServiceResponse<IEnumerable<TModel>>(result);
        }

        public virtual async Task<ServiceResponse<TModel>> GetByIdAsync(TId id)
        {
            var result = _mapper.Map<TModel>(await _genericRepo.GetByIdAsync(id));
            return new ServiceResponse<TModel>(result);
        }

        public virtual async Task<ServiceResponse<TModel>> UpdateAsync(TModel model)
        {
            var entity = _mapper.Map<TEntity>(model);
            await _genericRepo.UpdateAsync(entity);
            await _genericRepo.SaveChangesAsync();

            return new ServiceResponse<TModel>(model);
        }
        public virtual async Task<ServiceResponse<IEnumerable<TModel>>> FilterByAsync(Expression<Func<TEntity, bool>> criteria, List<string>? includes = null)
        {

            var result = _mapper.Map<IEnumerable<TModel>>(await _genericRepo.FilterBy(criteria, includes).ToListAsync());
            return new ServiceResponse<IEnumerable<TModel>>(result);
        }

        public async Task ExecuteInTransactionAsync(Func<Task> action)
        {
             await _genericRepo.ExecuteInTransactionAsync(action);
        }
        /// <summary>
        ///  Get First Or defoult by Creteria (filter)
        /// </summary>
        /// <param name=""></param>
        /// <param name="includes"></param>
        /// <returns></returns>
        public async Task<TEntity> FirstOrDefaultEntityAsync(Expression<Func<TEntity,bool>> criteria, List<string>? includes=null)
        {
            return await _genericRepo.FindByAsync(criteria, includes);
        }
        public async Task<TModel> FirstOrDefaultModelAsync(Expression<Func<TEntity, bool>> criteria, List<string>? includes=null)
        {
            return _mapper.Map<TModel>(await _genericRepo.FindByAsync(criteria, includes));
        }
    }
}
