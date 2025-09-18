using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.ApplicationServices.ViewModels;
using Identity.Provider.Controllers.AdminDashBoard;
using Identity.Provider.Core.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Identity.Provider.Controllers.AdminDashBoard
{
    [Route("Dashboard/api/[controller]")]
    [ApiController]
    public class IdentityController : BaseController
    {
        private readonly IAuthService _authService;
        private readonly IClientService _clientService;
        public IdentityController(IAuthService authService ,IClientService clientService)
        {
            _authService = authService;
            _clientService = clientService;
        }




        



        // DashBoard Login Only
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto user) => GetAPIResponse (await _authService.LoginAsync(user));

        [HttpGet("GetClientLookup")]
        public async Task<IActionResult> GetClientLookup() => GetAPIResponse( await _clientService.GetAllClientLookUpAsync());






    }
}
