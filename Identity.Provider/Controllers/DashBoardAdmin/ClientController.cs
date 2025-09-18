using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Provider.Controllers.AdminDashBoard
{
    [Authorize(Roles = StringConstants.Roles.SuperAdmin)]
    public class ClientController : BaseAdminController
    {
        private readonly IClientService _clientService;
        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] ClientDto client) => GetAPIResponse(await _clientService.AddAsync(client));
        [HttpPost("AddClientScope")]
        public async Task<IActionResult> AddClientScope(ClientScopeDto scope) => GetAPIResponse(await _clientService.AddAPIScope(scope.ClientId, scope.Name));
        [HttpPost("Update")]
        public async Task<IActionResult> Update([FromBody] ClientDto client) => GetAPIResponse(await _clientService.UpdateAsync(client));
        [HttpGet("GetAll")]
       
        public async Task<IActionResult> GetAll() => GetAPIResponse(await _clientService.GetAllAsync());

        [HttpPost("Delete/{id}")]
        public async Task<IActionResult> Delete(int id) => GetAPIResponse(await _clientService.DelteAsync(id));
        //[HttpPost("AddResource")]
        //public async Task<IActionResult> AddResource(IdentityResource resource) => GetAPIResponse(await _configrationService.AddIdentityResourcesAsync(resource));

    }
}
