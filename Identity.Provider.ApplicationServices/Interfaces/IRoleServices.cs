using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.AdminClients;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.Core.Entities;

namespace Identity.Provider.ApplicationServices.Interfaces
{
    public interface IRoleServices
    {
        Task<ServiceResponse<RoleViewDto>> CreateRoleAsync(RoleDto roleDto);
        Task<ServiceResponse<Role>> DeleteRoleAsync(string roleId);
        Task<ServiceResponse<RoleViewDto>> UpdateRoleAsync(RoleDto roleDto);
        Task<ServiceResponse<List<RoleViewDto>>> GetAllAsync();
        Task<ServiceResponse<List<RoleViewDto>>> GetAllClientRolesAsync();
        Task<ServiceResponse<RoleViewDto>> GetRoleByIdAsync(string roleId);
        Task<ServiceResponse<RoleViewDto>> UpdateAdminRoleAsync(AdminRoleDto roleDto);
    }
}
