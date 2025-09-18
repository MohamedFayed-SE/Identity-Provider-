using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.Core.Entities.Identity.Scope;
using Identity.Provider.Core.Interfaces;
using Identity.Provider.Core.Repositories;
using Identity.Provider.Core.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace Identity.Provider.ApplicationServices.Services.IdentityServices
{
    public class ScopeService : BaseService<ApiScope, APiScopeDto, int>,
        IScopeServices
    {
        private readonly IGenericRepository<ApiScope, int> _scopeReposiotry;
        private readonly IMapper _mapper;
        public ScopeService(IGenericRepository<ApiScope,int> scopeReposiotry
            , IMapper mapper)
           : base(scopeReposiotry, mapper)
        {
            _scopeReposiotry = scopeReposiotry;
            _mapper = mapper;
        }

        public override Task<ServiceResponse<IEnumerable<APiScopeDto>>> GetAllAsync()
        {

            return base.GetAllAsync(new List<string>() { "ScopeClaims", "ApiScopeProperties" });
        }
        public override async Task<ServiceResponse<APiScopeDto>> AddAsync(APiScopeDto model)
        {
            if (await _scopeReposiotry.IsExsistAsync(s => s.Name.ToLower() == model.Name.ToLower()))
                return new ValidationErrorServiceResponse<APiScopeDto>("Scope is Alread Defined");

            return await base.AddAsync(model);
        }
        public override async Task<ServiceResponse<APiScopeDto>> UpdateAsync(APiScopeDto model)
        {
            var scope = await _scopeReposiotry.FindByAsync(s => s.Id == model.Id, new List<string>() { "ScopeClaims", "ApiScopeProperties" });

            var updatedScope = model.ToEntity();
            scope.ScopeClaims = updatedScope.ScopeClaims;
            scope.ApiScopeProperties = updatedScope.ApiScopeProperties;
            scope.DisplayName = updatedScope.DisplayName;
            scope.Description = updatedScope.Description;
            // scope.Updated=DateTime.Now;
            await _scopeReposiotry.UpdateAsync(scope);
            await _scopeReposiotry.SaveChangesAsync();

            return new ServiceResponse<APiScopeDto>(model);
        }
        public async Task<ScopeConiguration> GetScopeConfigurationAsync(string scopeName)
        {
            var scope = await _scopeReposiotry.FindByAsync(s => s.Name == scopeName, new List<string>() { "ApiScopeProperties" });
            return scope.ToScopeDto().Coniguration;
        }

        public async Task<bool> IsExistScopesAsync(List<string> scopes)
        {
            var result = await _scopeReposiotry.FilterBy(s => scopes.Contains(s.Name)).ToListAsync();
            return result.Count != scopes.Count ? false : true;
        }
        public async Task<List<APiScopeDto>> GetScopesAsync(List<string> scopes)
        {
            var result = await _scopeReposiotry.FilterBy(s => scopes.Contains(s.Name), new List<string>() { "ApiScopeProperties" }).ToListAsync();
            return _mapper.Map<List<APiScopeDto>>(result);
        }
    }
}
