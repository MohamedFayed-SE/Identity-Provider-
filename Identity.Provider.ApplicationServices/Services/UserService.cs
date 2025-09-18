using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Customizations;
using Identity.Provider.ApplicationServices.DTO.Filtration;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Exceptions;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.ApplicationServices.Interfaces.Lookups;
using Identity.Provider.ApplicationServices.Interfaces.Notifications;
using Identity.Provider.ApplicationServices.Services.LookupsServices;
using Identity.Provider.ApplicationServices.ViewModels;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Identity.Provider.ApplicationServices.Services
{
    public class UserService : IUserService
    {
        private readonly UserManagerCustomization _userManager;
        private readonly RoleManagerCustomization _roleManager;
        private readonly IClientService _clientService;
        private readonly ICredentialComplexityService _credentialComplexityService;
        private readonly ILogger<UserService> _logger;
        private readonly IQueueService _queueService;
        private readonly IAuthService _authService;
        private readonly INotificationService _notifiactionService;


        public UserService(
            UserManagerCustomization userManager
           , ICredentialComplexityService credentialComplexityService
            , IAuthService authService
            , IQueueService queueService
            , RoleManagerCustomization roleManager
            , INotificationService notifiactionService
            , IClientService clientService
            , ILogger<UserService> logger)
        {
           
            _logger = logger;
            _credentialComplexityService = credentialComplexityService;
            _userManager = userManager;
           _queueService = queueService;
            _authService = authService;
            _roleManager=roleManager;
            _notifiactionService = notifiactionService;
            _clientService = clientService;

        }

        public async Task<ServiceResponse<string>> DisabUserAsync(string UserId)
        {
            var user = await _userManager.FindByIdAsync(UserId);
            if (user is null)
                return new ValidationErrorServiceResponse<string>("Invalid User");
            
            if(!isAuthrized(user.ClientId.Value))
                return new UnAuthrizedServiceResponse<string>();


            var result = await _userManager.DisableUser(user);
            if (!result.Succeeded)
                return new ValidationErrorServiceResponse<string>(result.Errors);

            return new SuccessServiceResponse<string>("Disabled Successfully");
        }

        public async Task<ServiceResponse<string>> EnableUserAsync(string UserId)
        {

            var user = await _userManager.FindByIdAsync(UserId);
            if (user is null)
                return new ValidationErrorServiceResponse<string>("Invalid User");

            if (!isAuthrized(user.ClientId.Value))
                return new UnAuthrizedServiceResponse<string>();

            var result = await _userManager.EnableUser(user);
            if (!result.Succeeded)
                return new ValidationErrorServiceResponse<string>(result.Errors);

            return new SuccessServiceResponse<string>("Enabled Successfully");
        }
        public async Task<ServiceResponse<string>> UpdateAsync(UserInfoDto userInfo)
        {
            var userId = _userManager.GetCurrentUserId();
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return new ValidationErrorServiceResponse<string>("Invalid User");

            if (!string.IsNullOrWhiteSpace(userInfo.Email))
                 user.Email = userInfo.Email;

            if (!string.IsNullOrWhiteSpace(userInfo.FirstName))
                user.FirstName = userInfo.FirstName;

            if (!string.IsNullOrWhiteSpace(userInfo.LastName))
                user.LastName = userInfo.LastName;

            var updated = await  _userManager.UpdateAsync(user);
            if(!updated.Succeeded)
                return new ValidationErrorServiceResponse<string>(updated.Errors);
            else
            return new SuccessServiceResponse<string>("Updated Successfully");
        }

        public async Task<ServiceResponse<FiltertationResponse<List<UserDto>>>> GetAllAsync(UserFiltrationDto filtrationDto)
        {
            var query = _userManager.Users;

            if (!_userManager.IsSuperAdmin())
               query = query.Where(s=>s.ClientId==_userManager.GetCurrentUserClientId());

            if (!string.IsNullOrWhiteSpace(filtrationDto.UserName))
               query= query.Where(u => u.NormalizedUserName == filtrationDto.UserName.ToUpper());

            if (!string.IsNullOrWhiteSpace(filtrationDto.PhoneNumber))
                query = query.Where(u => u.PhoneNumber.Contains(filtrationDto.PhoneNumber));

            if (!string.IsNullOrWhiteSpace(filtrationDto.Email))
                query = query.Where(u => u.NormalizedEmail.Contains(filtrationDto.Email.ToUpper()));

            if (!string.IsNullOrWhiteSpace(filtrationDto.ClientName))
                query = query.Include(u=>u.Client)
                   .Where(u => u.Client.ClientName.ToLower() == filtrationDto.ClientName.ToLower());

            if (filtrationDto.IsLocked.HasValue)
                query = query.Where(u => u.LockoutEnd.HasValue);
            if (filtrationDto.Status.HasValue)
                query = query.Where(u => u.Status == filtrationDto.Status);

            var users = await query.Skip(filtrationDto.Skip).Take(filtrationDto.Take)
                .Select(u=>new UserDto
                {
                    //FirstName = u.FirstName,
                    //LastName = u.LastName,
                    Id=u.Id,
                    ClientName=u.Client.ClientId,
                    PhoneNumber=u.PhoneNumber,
                    Email=u.Email,
                    CreatedAt= u.CreatedAt.HasValue ? u.CreatedAt.Value.ToString("d/M/yyyy hh:mm tt"):null,
                    ExpireAt =u.ExpireAt.HasValue ? u.ExpireAt.Value.ToString("d/M/yyyy hh:mm tt") : null,
                    LockoutEnd = u.LockoutEnd.HasValue ? u.LockoutEnd.Value.LocalDateTime.ToString("hh:mm tt") : null,
                    PasswordLockedCount =u.PasswordLockedCount,
                    PinAccessFailedCount=u.PinAccessFailedCount,
                    PinLockedCount=u.PinLockedCount,
                    Status = u.Status.ToString(),
                    UserName = u.UserName,
                    UserType = u.UserType.ToString(),
                    PasswordFailedCount=u.AccessFailedCount,
                   

                })
                .ToListAsync();
            var totalRecords = await _userManager.Users.CountAsync();

            var result= new FiltertationResponse<List<UserDto>>(users,totalRecords);
            return new ServiceResponse<FiltertationResponse<List<UserDto>>>(result);



        }
        public async Task<ServiceResponse<string>> CreateUsersAsync(List<CreateUserDto> users)
        {
            await _queueService.PublishAsync("Users", users);
            return new SuccessServiceResponse<string>("Success");
        }
        public async Task<ServiceResponse<string>> CreateUserAsync(CreateUserDto model)
        {
           
                 
            if (!_userManager.IsAuthrized(model.ClientId))
                return new UnAuthrizedServiceResponse<string>();
            var user = new RegistrationUserDto()
            {
                UserName = model.UserName,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                ClientId = model.ClientId,
                IsPhone = model.isPhone,
                PhoneNumber = model.PhoneNumber,
                RoleId = model.RoleId,

            };
            return await _authService.RegistrationAsync(user,true);
        }
        /// <summary>
        /// Create CLient Admin User That manage Data Realted to His Client
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<ServiceResponse<string>> CreateAdminUserAsync(CreateClientAdminUserDTo model)
        {

            try
            {
                if (!_userManager.IsSuperAdmin())
                    return new UnAuthrizedServiceResponse<string>();
                var DashBoardAdminRole = await _roleManager.Roles
                     .FirstOrDefaultAsync(r => r.ClientId == model.ClientId && r.Name == StringConstants.Roles.DashBaordAdmin); ;
                var user = new RegistrationUserDto()
                {
                    UserName = model.UserName,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    ClientId = model.ClientId,
                    IsPhone = model.isPhone,
                    PhoneNumber = model.PhoneNumber,
                    RoleId = DashBoardAdminRole.Id,
                    

                };
                var client = await _clientService.FirstOrDefaultEntityAsync(s => s.Id == model.ClientId,
                    new List<string> { "AllowedGrantTypes", "Claims" });
                var result = await _userManager.CreateClientAdminUserAsync(user, client);
                var Identifier = !string.IsNullOrWhiteSpace(model.Email) ? model.Email : model.PhoneNumber;
                if (result != null)
                {
                    var sended = await _notifiactionService.
                        SendDefualtCredentialNotificationAsync(client, Identifier, user.Password, model.isPhone);
                    if (sended)
                        return new SuccessServiceResponse<string>("User Created Successfully");
                    else
                        return new ValidationErrorServiceResponse<string>("Error While Sending Credential");
                }
                else
                    return new ValidationErrorServiceResponse<string>("Error while creating User");
            }
            catch (Exception ex)
            {
                throw  ex;
            }

           



        }
        public async Task<ServiceResponse<string>> VerifiyIdentiferAsync(VerifingIdentifierDto identifier)
        {
            try
            {
                var currentUserId = _userManager.GetCurrentUserId();
                var currentUser = await _userManager.GetUserWithAllClientInfoAsync(s => s.Id == currentUserId);
                if (currentUser.EmailConfirmed && !identifier.isPhone)
                    return new ValidationErrorServiceResponse<string>("Email Already Verified");

                else if (currentUser.PhoneNumberConfirmed && identifier.isPhone)
                    return new ValidationErrorServiceResponse<string>("Phone Number Already Verified");

                var result = await _userManager.VerifyIdentifierAsync(currentUser, identifier.OTP, identifier.isPhone);
                if (!result.Succeeded)
                    return new ValidationErrorServiceResponse<string>(result.Errors);

                else
                    return new SuccessServiceResponse<string>("Identifier Verified Successfully");
            } catch(Exception ex)
            {
                throw ex;
            }
           


        }

        public async Task<ServiceResponse<string>> CreatePinCodeAsync(PinCodeDto model)
        {
            var userId = _userManager.GetCurrentUserId();
            var user = await _userManager.GetUserWithAllClientInfoAsync(u=>u.Id==userId);
            if (user is null)
                return new ValidationErrorServiceResponse<string>("Invalid User");

            #region Validate Updating PinCode
            if (!string.IsNullOrWhiteSpace(user.PinCode))
                return new ValidationErrorServiceResponse<string>("Cannot Update PinCode");
            #endregion;
           var isValidPin= _credentialComplexityService.IsValidComplixty(user.Client.PinCodeComplexity,model.PinCode);
            if(!isValidPin)
                 return new ValidationErrorServiceResponse<string>("Invalid Pin Formate");

            user.PinCode =Converter.Hasher.HashData(model.PinCode);
            var updated = await _userManager.UpdateAsync(user);
            if (!updated.Succeeded)
                return new ValidationErrorServiceResponse<string>(updated.Errors);
            else
                return new SuccessServiceResponse<string>("Created Successfully");
        }
        private bool isAuthrized(int userClientId)
        {
            if (!_userManager.IsSuperAdmin() && _userManager.GetCurrentUserClientId() != userClientId)
                return false;
            else
                return true;
        }



    }
}
