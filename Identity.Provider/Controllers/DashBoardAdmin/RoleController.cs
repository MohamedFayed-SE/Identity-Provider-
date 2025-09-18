using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.ViewModels;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Identity.Provider.Controllers.AdminDashBoard
{

    [Authorize(Roles = StringConstants.Roles.SuperAdmin+","+StringConstants.Roles.DashBaordAdmin)]
    public class RoleController : BaseAdminController
    {
        private readonly IRoleServices _roleService;
        public RoleController(IRoleServices roleService)
        {
            _roleService = roleService;
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync() => GetAPIResponse(await _roleService.GetAllAsync());
        [HttpGet("GetAllClientRoles")]
        public async Task<IActionResult> GetAllClientRoles() => GetAPIResponse(await _roleService.GetAllClientRolesAsync());
        [HttpGet("GetById")]
        public async Task<IActionResult> GetById(string roleId) => GetAPIResponse(await _roleService.GetRoleByIdAsync(roleId));
        [HttpPost("Add")]
        public async Task<IActionResult> CreateRole(RoleDto role) => GetAPIResponse(await _roleService.CreateRoleAsync(role));




        [HttpPost("Update")]
        public async Task<IActionResult> Update(RoleDto roleDto) => GetAPIResponse(await _roleService.UpdateRoleAsync(roleDto));



        // PUT api/<IdentityController>/5
        [HttpPost("Delete")]
        public async Task<IActionResult> Delete(string id) => GetAPIResponse(await _roleService.DeleteRoleAsync(id));

    }
}
