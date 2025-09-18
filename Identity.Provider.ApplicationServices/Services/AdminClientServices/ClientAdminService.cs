using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Customizations;
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.AdminClients;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.Interfaces.AdminClient;
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Interfaces;
using Identity.Provider.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Identity.Provider.ApplicationServices.Services.AdminClientServices
{
    public class ClientAdminService:IClientAdminService
    {
        private readonly IGenericRepository<Client, int> _clientRepo;
        private readonly UserManagerCustomization _userManager;
        private readonly IRoleServices _roleSerivce;
        public ClientAdminService(
            IGenericRepository<Client, int> clientRepo
            , UserManagerCustomization userManager
             ,IRoleServices roleSerivce)
        {
            _clientRepo = clientRepo;
            _userManager = userManager;
            _roleSerivce = roleSerivce;

        }
        #region client Methods
        public async Task<ServiceResponse<string>> EditClientAsync(AdminClientDto model)
        {
            if (!_userManager.IsAuthrized(model.ClientId))
                return new UnAuthrizedServiceResponse<string>();
            var client = await _clientRepo.GetByIdAsync(model.ClientId);
            
             if(model.ExpireAt !=null)
                client.ExpireAt=model.ExpireAt;
            if (model.Status != null)
                client.Status = model.Status.Value;
            await  _clientRepo.UpdateAsync(client);

            return new SuccessServiceResponse<string>("Client Updated Successfully");
        }
        public async Task<ServiceResponse<List<AdminClientDto>>> GetAdminClients()
        {
            var userSession = _userManager.GetCurrentUserInfo();
            if (!userSession.ManageClients)
                return new UnAuthrizedServiceResponse<List<AdminClientDto>>();

            var authrizedClients = await _clientRepo.FilterBy(s => userSession.ManageClientsIds.Contains(s.Id))
                .Select(s => new AdminClientDto()
                {
                    ClientId = s.Id,
                    ClientIdentifier = s.Identifier,
                    ExpireAt = s.ExpireAt,
                    ClientName = s.ClientName,
                }).ToListAsync();

            return new SuccessServiceResponse<List<AdminClientDto>>(authrizedClients);

        }
        #endregion

        #region admin role methods
        public async Task<ServiceResponse<RoleViewDto>> CreateRoleAsync(AdminRoleDto adminRole)
        {

            var role = new RoleDto()
            {
                ClientId = _userManager.GetCurrentUserClientId(),
                Name = adminRole.Name,
                Permissions = adminRole.Permissions,
                ManagedClientsIds = null,
                ManageClients = false,
            };
           return  await _roleSerivce.CreateRoleAsync(role);
        }
        public async Task<ServiceResponse<RoleViewDto>> UpdateRoleAsync(AdminRoleDto adminRole)
        {
            return await _roleSerivce.UpdateAdminRoleAsync(adminRole);
        }

        #endregion;



    }
}
