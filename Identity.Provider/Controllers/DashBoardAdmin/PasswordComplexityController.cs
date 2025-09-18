
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.Interfaces.Lookups;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Provider.Controllers.AdminDashBoard
{

    [Authorize(Roles = StringConstants.Roles.SuperAdmin)]
    public class PasswordComplexityController : BaseAdminController
    {
        private readonly ICredentialComplexityService _passwordComplixtyService;
        public PasswordComplexityController(ICredentialComplexityService passwordComplexityServices)
        {
            _passwordComplixtyService = passwordComplexityServices;
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll() =>
        GetAPIResponse(await _passwordComplixtyService.GetAllAsync());

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] CredentialComplexity model) =>
            GetAPIResponse(await _passwordComplixtyService.AddAsync(model));
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] CredentialComplexity model) =>
            GetAPIResponse(await _passwordComplixtyService.UpdateAsync(model));
        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> Delete(int id) =>
           GetAPIResponse(await _passwordComplixtyService.DelteAsync(id));



    }
}
