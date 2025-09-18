using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.Core.Entities.Identity.Scope;
using Identity.Provider.Core.Interfaces;

namespace Identity.Provider.ApplicationServices.Interfaces.Identity
{
    public interface IScopeServices : IBaseServices<ApiScope, APiScopeDto, int>
    {
        Task<ScopeConiguration> GetScopeConfigurationAsync(string scopeName);
        Task<bool> IsExistScopesAsync(List<string> scopes);
        Task<List<APiScopeDto>> GetScopesAsync(List<string> scopes);
    }
}
