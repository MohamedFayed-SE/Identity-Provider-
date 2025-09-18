using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO.AdminClients;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Responses;

namespace Identity.Provider.ApplicationServices.Interfaces.AdminClient
{
    public interface IClientAdminService
    {
        Task<ServiceResponse<string>> EditClientAsync(AdminClientDto model);
        Task<ServiceResponse<List<AdminClientDto>>> GetAdminClients();
        Task<ServiceResponse<RoleViewDto>> CreateRoleAsync(AdminRoleDto adminRole);
        Task<ServiceResponse<RoleViewDto>> UpdateRoleAsync(AdminRoleDto adminRole);
    }
}
