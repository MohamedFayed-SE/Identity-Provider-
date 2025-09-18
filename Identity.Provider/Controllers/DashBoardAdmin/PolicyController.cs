
using Identity.Provider.ApplicationServices.DTO;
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
    public class PolicyController : BaseAdminController
    {
        private readonly IPolicyService _clientPolicyService;
        public PolicyController(IPolicyService actionService)
        {
            _clientPolicyService = actionService;
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll() =>
        GetAPIResponse(await _clientPolicyService.GetAllAsync());

        [HttpGet("GetPolicyActions")]
        public async Task<IActionResult> GetPolicyActions() =>
        GetAPIResponse(await _clientPolicyService.GetPolicyActionsAsync());

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] PolicyDto model) =>
            GetAPIResponse(await _clientPolicyService.AddAsync(model));
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] PolicyDto model) =>
            GetAPIResponse(await _clientPolicyService.UpdateAsync(model));
        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> Delete( int id) =>
           GetAPIResponse(await _clientPolicyService.DelteAsync(id));



    }
}
