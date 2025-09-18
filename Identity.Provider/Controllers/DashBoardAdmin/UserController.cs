using Identity.Provider.ApplicationServices.Customizations;
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.Filtration;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.Services;
using Identity.Provider.ApplicationServices.Services.LookupsServices;
using Identity.Provider.ApplicationServices.ViewModels;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Identity.Provider.Core.Utility.StringConstants;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Identity.Provider.Controllers.AdminDashBoard
{
    [Authorize(Roles = StringConstants.Roles.SuperAdmin + "," + StringConstants.Roles.DashBaordAdmin)]
    public class UserController : BaseAdminController
    {
        private readonly IUserService _userService;
      


        public UserController(IUserService userService
            )
        {
            _userService = userService;
          
           
        }



        [HttpPost("Create")]
        [Authorize(Policy = StringConstants.Policy.EnableDefaultCredential)]
        public async Task<IActionResult> Create([FromBody] CreateUserDto model)
        {
            
            return GetAPIResponse(await _userService.CreateUserAsync(model));
        }

        [HttpPost("CreateAdminUser")]
        [Authorize(Roles=StringConstants.Roles.SuperAdmin)]
        public async Task<IActionResult> CreateAdminUserAsync([FromBody] CreateClientAdminUserDTo model)
        {

            return GetAPIResponse(await _userService.CreateAdminUserAsync(model));
        }

       


        [HttpPost("Disable")]
        public async Task<IActionResult> Disable(string UserId) => GetAPIResponse(await _userService.DisabUserAsync(UserId));

        [HttpPost("Enable")]
        public async Task<IActionResult> Enable(string UserId) => GetAPIResponse(await _userService.EnableUserAsync(UserId));
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromQuery] UserFiltrationDto filtrationDto) =>
            GetAPIResponse(await _userService.GetAllAsync(filtrationDto));
        //[HttpPost("ResendDefaultCredential")]
        //public async Task<IActionResult> ResendDefaultCredential([FromBody] IdentifierDto model) =>
        //   GetAPIResponse(await _authService.ResendDefaultCredentialAsync(model));





    }
}
