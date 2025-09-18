
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Provider.Controllers.AdminDashBoard
{
    [Authorize(Roles = StringConstants.Roles.SuperAdmin)]
    public class ScopeController : BaseAdminController
    {
        private readonly IScopeServices _scopeServices;
        public ScopeController(IScopeServices scopeServices)
        {
            _scopeServices = scopeServices;
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll() =>
        GetAPIResponse(await _scopeServices.GetAllAsync());

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] APiScopeDto scope) => GetAPIResponse(await _scopeServices.AddAsync(scope));
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] APiScopeDto scope) => GetAPIResponse(await _scopeServices.UpdateAsync(scope));
        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> Delete(int id) => GetAPIResponse(await _scopeServices.DelteAsync(id));



    }
}
