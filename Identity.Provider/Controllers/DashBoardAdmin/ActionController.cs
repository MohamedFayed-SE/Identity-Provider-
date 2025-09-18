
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
    public class ActionController : BaseAdminController
    {
        private readonly IActionService _actionService;
        public ActionController(IActionService actionService)
        {
            _actionService = actionService;
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll() =>
        GetAPIResponse(await _actionService.GetAllAsync());

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] ActionDto model) =>
            GetAPIResponse(await _actionService.AddAsync(model));
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] ActionDto model) =>
            GetAPIResponse(await _actionService.UpdateAsync(model));
        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> Delete(int id) =>
           GetAPIResponse(await _actionService.DelteAsync(id));



    }
}
