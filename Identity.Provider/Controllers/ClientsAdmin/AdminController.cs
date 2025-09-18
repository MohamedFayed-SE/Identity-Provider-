using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.Controllers.AdminDashBoard;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Provider.Controllers.ClientsAdmin
{
    
    public class AdminController : BaseAdminController
    {
        private readonly IClientService _clientService;
       public AdminController(IClientService clientService) 
        { 
            _clientService = clientService;
        }


    }
}
