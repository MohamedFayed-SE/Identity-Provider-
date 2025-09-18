using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Identity.Provider.ApplicationServices.Customizations;
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.AdminClients;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Exceptions;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Interfaces;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Identity.Provider.ApplicationServices.Services
{
    public class RoleServices:IRoleServices
    {
        private readonly RoleManagerCustomization _roleManager;
        private readonly UserManagerCustomization _userManager;
        private readonly IGenericRepository<IdentityRoleClaim<string>,string> _roleClaim;
        private readonly IClientService _clientService;
        private readonly ILogger<RoleServices> _logger;
        private readonly IMapper _mapper;
        public RoleServices(RoleManagerCustomization roleManager 
             ,ILogger<RoleServices> logger
            , UserManagerCustomization userManager
            , IGenericRepository<IdentityRoleClaim<string>,string> roleClaim
            ,IClientService clientService
            ,IMapper mapper
            )
        {
            _roleManager = roleManager;
            _clientService = clientService;
            _logger = logger;
            _mapper= mapper;
            _roleClaim = roleClaim;
            _userManager = userManager;
        }
        public async Task<ServiceResponse<List<RoleViewDto>>> GetAllAsync()
        {
            
            try
            {
                var roles =new List<RoleViewDto>();
                if(_userManager.IsSuperAdmin())
                    roles= await _roleManager.Roles.AsNoTracking().Include("Client").ProjectTo<RoleViewDto>(_mapper.ConfigurationProvider).ToListAsync();
                else
                    roles = await _roleManager.Roles.Where(r=>r.ClientId==_userManager.GetCurrentUserClientId())
                        .AsNoTracking().Include("Client").ProjectTo<RoleViewDto>(_mapper.ConfigurationProvider).ToListAsync();

                return new ServiceResponse<List<RoleViewDto>>(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred in {MethodName} at {Time}.", nameof(UpdateRoleAsync), DateTime.UtcNow);
                throw ex;
            }

        }
        public async Task<ServiceResponse<List<RoleViewDto>>> GetAllClientRolesAsync()
        {
            try
            {
             

                var roles = await _roleManager.Roles.AsNoTracking().Include("Client")
                    .Where(s => s.ClientId == _userManager.GetCurrentUserClientId())
                    .ProjectTo<RoleViewDto>(_mapper.ConfigurationProvider).ToListAsync();

                return new ServiceResponse<List<RoleViewDto>>(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred in {MethodName} at {Time}.", nameof(UpdateRoleAsync), DateTime.UtcNow);
                throw ex;
            }

        }
        public async Task<ServiceResponse<RoleViewDto>> GetRoleByIdAsync(string roleId)
        {
            try
            {

                var role = await _roleManager.Roles.AsNoTracking().Include("Client").ProjectTo<RoleViewDto>(_mapper.ConfigurationProvider).FirstOrDefaultAsync(s => s.Id == roleId);
                if (role is null)
                    return new ValidationErrorServiceResponse<RoleViewDto>("InValid Data");
              var roleCliams=await _roleClaim.FilterBy(s=>s.RoleId==roleId).ToListAsync();
                role.Permissions=roleCliams.Where(s=>s.ClaimType==StringConstants.ClaimType.Permission)
                    .Select(s=>s.ClaimValue).ToList();

                role.ManageClientsIds = roleCliams.Where(s => s.ClaimType == StringConstants.ClaimType.ManageClientsIds)?
                    .Select(s => s.ClaimValue).ToList();
                return new ServiceResponse<RoleViewDto>(role);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred in {MethodName} at {Time}.", nameof(UpdateRoleAsync), DateTime.UtcNow);
                throw ex;
            }

        }
        public async Task<ServiceResponse<RoleViewDto>> UpdateRoleAsync(RoleDto roleDto)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(roleDto.Id);
                if (role is null)
                    return new ValidationErrorServiceResponse<RoleViewDto>("Role Not Found");
                
                role.Name = roleDto.Name;
                role.NormalizedName = roleDto.Name.ToUpper();
                var result = await _roleManager.UpdateAsync(role);
                if (!result.Succeeded)
                    return new ValidationErrorServiceResponse<RoleViewDto>(result.Errors);

                await UpdateRoleClaimsAsync(roleDto);
                
                var roleView = _mapper.Map<RoleViewDto>(role);
                return new ServiceResponse<RoleViewDto>(roleView);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred in {MethodName} at {Time}.", nameof(UpdateRoleAsync), DateTime.UtcNow);
                throw ex;
            }

        }
        public async Task<ServiceResponse<RoleViewDto>> UpdateAdminRoleAsync(AdminRoleDto roleDto)
        {
            try
            {

                var role = await _roleManager.FindByIdAsync(roleDto.Id);
                if (role is null)
                    return new ValidationErrorServiceResponse<RoleViewDto>("Role Not Found");

                if (role.ClientId != _userManager.GetCurrentUserClientId())
                    return new UnAuthrizedServiceResponse<RoleViewDto>();

                role.Name = roleDto.Name;
                role.NormalizedName = roleDto.Name.ToUpper();
                var result = await _roleManager.UpdateAsync(role);
                if (!result.Succeeded)
                    return new ValidationErrorServiceResponse<RoleViewDto>(result.Errors);

                await UpdateRoleClaimsAsync(roleDto);

                var roleView = _mapper.Map<RoleViewDto>(role);
                return new ServiceResponse<RoleViewDto>(roleView);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred in {MethodName} at {Time}.", nameof(UpdateRoleAsync), DateTime.UtcNow);
                throw ex;
            }

        }
        public async Task<ServiceResponse<RoleViewDto>> CreateRoleAsync(RoleDto roleDto)
        {
            try
            {
                var role = new Role();
                await _roleClaim.ExecuteInTransactionAsync(async () =>
                {

                    role = new Role() { 
                        Name = roleDto.Name, 
                        ClientId = roleDto.ClientId,
                        NormalizedName=roleDto.Name.ToUpper(),
                        ManageClients=roleDto.ManageClients
                    };
                    var created = await _roleManager.CreateAsync(role);
                

                    if (!created.Succeeded)
                        throw new ValidationErrorException(created.Errors);
                    roleDto.Id = role.Id;
                   await AddRoleClaimsAsync(roleDto);
                   
                });
               
                var roleView = _mapper.Map<RoleViewDto>(role);
                return new ServiceResponse<RoleViewDto>(roleView);
               

            }
            catch (Exception ex)
            {

                _logger.LogError($"Message:{ex.Message} InnerExceptions:{ex.InnerException}");
                throw ex;
            }

        }


        public async Task<ServiceResponse<Role>> DeleteRoleAsync(string roleId)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(roleId);
                if (role is null)
                    throw new NotFoundException($"Cannot Found Role With Id {roleId}");
                var result = await _roleManager.DeleteAsync(role);
                if (!result.Succeeded)
                    throw new UnHandledErrorException(result.Errors);
                return new ServiceResponse<Role>(role);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Message:{ex.Message},InnerExceptions:{ex.InnerException}");
                throw ex;
            }


        }


        #region private Methods
        private async Task AddRoleClaimsAsync(RoleDto roleDto)
        {
           
            var roleClaims = roleDto.Permissions.Select(s => new IdentityRoleClaim<string>()
            {
                ClaimType = StringConstants.ClaimType.Permission,
                ClaimValue = s,
                RoleId = roleDto.Id

            }).ToList();

            if(roleDto.ManageClients)
            {
                var MangedClientsIds = roleDto.ManagedClientsIds.Select(s => new IdentityRoleClaim<string>()
                {
                    ClaimType = StringConstants.ClaimType.ManageClientsIds,
                    ClaimValue = s.ToString(),
                    RoleId = roleDto.Id

                }).ToList();
                roleClaims.AddRange(MangedClientsIds);
            }
           

            await _roleClaim.AddRangeAsync(roleClaims);
            await _roleClaim.SaveChangesAsync();
        }
        private async Task AddRoleClaimsAsync(AdminRoleDto roleDto)
        {

            var roleClaims = roleDto.Permissions.Select(s => new IdentityRoleClaim<string>()
            {
                ClaimType = StringConstants.ClaimType.Permission,
                ClaimValue = s,
                RoleId = roleDto.Id

            }).ToList();

            await _roleClaim.AddRangeAsync(roleClaims);
            await _roleClaim.SaveChangesAsync();
        }
        private async Task UpdateRoleClaimsAsync(RoleDto roleDto)
        {

            var roleClaims = await _roleClaim.FilterBy(s => s.RoleId ==roleDto.Id).ToListAsync();
            if(roleClaims.Count>0)
             await  _roleClaim.RemoveRangeAsync(roleClaims);
             
          await  AddRoleClaimsAsync(roleDto); 
           
        }
        private async Task UpdateRoleClaimsAsync(AdminRoleDto roleDto)
        {

            var roleClaims = await _roleClaim.FilterBy(s => s.RoleId == roleDto.Id).ToListAsync();
            if (roleClaims.Count > 0)
                await _roleClaim.RemoveRangeAsync(roleClaims);

            await AddRoleClaimsAsync(roleDto);

        }

        #endregion
    }
}
