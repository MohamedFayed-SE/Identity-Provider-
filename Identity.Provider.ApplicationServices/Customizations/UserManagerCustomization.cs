using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Exceptions;
using Identity.Provider.ApplicationServices.Extensions;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.ApplicationServices.ViewModels;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.ValuObjects;
using Identity.Provider.Core.Interfaces;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using static Identity.Provider.Core.Utility.Enums;
using Identity.Provider.ApplicationServices.DTO.ExtenralProviders;
using static Identity.Provider.Core.Utility.StringConstants;
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.ApplicationServices.Interfaces.Lookups;
using Identity.Provider.ApplicationServices.Interfaces.Notifications;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Globalization;
using Identity.Provider.ApplicationServices.Services;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.Core.Entities.Identity.Client;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.AspNetCore.Http.HttpResults;
namespace Identity.Provider.ApplicationServices.Customizations
{
    public class UserManagerCustomization : UserManager<User>
    {
        private readonly IUserCredentialService _userCredentialService;
        private readonly ICredentialComplexityService _credentialComplexityService;
        private readonly IScopeServices _scopeServices;
        private readonly IUserOTPService _userOTPServices;
        private readonly IUserStore<User> _userStore;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IGenericRepository<UserDevice,int> _userDeviceRepo;
        private readonly IGenericRepository<IdentityUserRole<string>,string> _userRoles;
      
        private readonly IMapper _mapper;
        
        public UserManagerCustomization(IUserStore<User> store, IOptions<IdentityOptions> optionsAccessor, IPasswordHasher<User> passwordHasher,
                            IEnumerable<IUserValidator<User>> userValidators, IEnumerable<IPasswordValidator<User>> passwordValidators
                            , IUserCredentialService userCredentialService
                            , ICredentialComplexityService credentialComplexityService
                            , ILookupNormalizer keyNormalizer
                            , IGenericRepository<IdentityUserRole<string>, string> userRoles
                            , IScopeServices scopeServices
                            , IHttpContextAccessor httpContextAccessor
                            , IMapper mapper
                            , IUserOTPService userOTPServices
                            , IGenericRepository<UserDevice, int> userDeviceRepo
                            , IdentityErrorDescriber errors, IServiceProvider services
                            , ILogger<UserManager<User>> logger)
       : base(store, optionsAccessor, passwordHasher, userValidators, passwordValidators, keyNormalizer, errors, services, logger)
        {
            _userCredentialService = userCredentialService;
            _credentialComplexityService = credentialComplexityService;
            _scopeServices = scopeServices;
            _userOTPServices = userOTPServices;
            _userDeviceRepo = userDeviceRepo;
            _userStore = store;
            _mapper= mapper; 
            _httpContextAccessor = httpContextAccessor;
            _userRoles = userRoles;
        }

       

        public override async Task<User?> FindByEmailAsync(string email)
        {
           return await base.Users.FirstOrDefaultAsync(s => EF.Functions.Like(s.Email, $"%_{email}"));
           
        }
        public async Task<User> CreateClientUserAsync(RegistrationUserDto model,Client client,string password)
        {
            try
            {
               
               
                var user = await IsExistsAsync(model,client);
                if(user != null)
                    throw new ValidationErrorException("User Already Exists",ValidationResponseStatus.UserExist);
                user = _mapper.Map<User>(model);

                if (client.TwoFactorEnabled())
                {
                    var identifierOTp = new IdentifierOTPDto(model.Email, model.PhoneNumber, model.OTP);
                        if (! await _userOTPServices.VerifyOTPAsync(identifierOTp,true))
                                throw new ValidationErrorException("Invalid OTP",ValidationResponseStatus.InValidOTP);
                        else
                            {
                                 VerifiyIdentifier(user, client, identifierOTp);
                            }
                }
                #region check Input Validation
                if (client.DefaultCredentialEnabled())
                    GenerateDefaultCredential(model, client);
                     

                else
                {
                    var validtionResult =  _credentialComplexityService.IsValidCredintial(model, client);
                    if (!validtionResult.Succeeded)
                        throw new ValidationErrorException(validtionResult.Errors);
                }
               
                #endregion; 
                

                #region Add Validation Fileds
           
                HandlingUserClient(user, model, client,model.IsPhone);
               var createdUser= await _userStore.CreateAsync(user,CancellationToken.None);

                if(!createdUser.Succeeded)
                    throw new ValidationErrorException(createdUser.Errors);

                await SaveCredintialAsync(new CredentialDto(model.Password, model.PinCode), user.Id, client);


                if (client.EnableDeviceBinding)
                    await AddUserDeviceAsync(user, model);
                #endregion
                 
                return user;

            }
            catch (Exception ex)
            {
                throw ex;
            }
           

         
        }
        public async Task<User> CreateClientAdminUserAsync(RegistrationUserDto model, Client client)
        {
            try
            {
                var user = await IsExistsAsync(model, client);
                if (user != null)
                    throw new ValidationErrorException("User Already Exists", ValidationResponseStatus.UserExist);
                user = _mapper.Map<User>(model);
               await  _userCredentialService.ExecuteInTransactionAsync(async () =>
                {
                   


                    GenerateDefaultCredential(model, client);

                    #region Add Validation Fileds

                    HandlingUserClient(user, model, client, model.IsPhone);
                    var createdUser = await _userStore.CreateAsync(user, CancellationToken.None);

                    if (!createdUser.Succeeded)
                        throw new ValidationErrorException(createdUser.Errors);

                    await SaveCredintialAsync(new CredentialDto(model.Password, model.PinCode), user.Id, client);


                    if (client.EnableDeviceBinding)
                        await AddUserDeviceAsync(user, model);
                    #endregion

                    var added = await AddToRoleByIdAsync(user, model.RoleId);
                    if (!added.Succeeded)
                        throw new ValidationErrorException(added.Errors);
                  
                });
                return user;




            }
            catch (Exception ex)
            {
                throw ex;
            }



        }
        public async Task<User> SetBiometricAsync(User user,string biometricValu)
        {
            user.SetBioMetric(biometricValu);
          await  base.UpdateAsync(user);
            return user;
        }
        
        public async Task<IdentityResult> AddToRoleByIdAsync(IdentityUser user, string roleId)
        {
           
           await _userRoles.AddAsync(new IdentityUserRole<string>
            {
                UserId = user.Id,
                RoleId = roleId
            });

            try
            {
               await _userRoles.SaveChangesAsync();
                return IdentityResult.Success;
            }
            catch (Exception ex)
            {
                return IdentityResult.Failed(new IdentityError { Description = ex.Message });
            }
        }
        /// <summary>
        ///  verifing identifier wihtout Updating User 
        /// </summary>
        /// <param name="user"></param>
        /// <param name="client"></param>
        /// <param name="identifierOTp"></param>
        public void VerifiyIdentifier(User user,Client client, IdentifierOTPDto identifierOTp)
        {
            if (client.VerifyIdentifers)
            {
                if (identifierOTp.isPhone)
                {
                    user.PhoneNumberConfirmed = true;
                   // user.EmailConfirmed = false;
                }

                else
                {
                    //user.PhoneNumberConfirmed = false;
                    user.EmailConfirmed = true;
                }

            }
        }
        public async Task<bool> BindedDevice(User user, DeviceBinding device)
        {

            var vefried = await _userOTPServices.VerifyOTPAsync(user, device.OTP, NotificationMessages.GeneratedForDeviceBinding);
            if (vefried)
            {
                UpdateDeviceInfo(user, device);
                await AddUserDeviceAsync(user, device);
                return true;
            }
            else
             return false;
        }
        public async Task<ResultValidation> AddUserDeviceAsync(User user,DeviceInfo device)
        {
            var result = new ResultValidation();

            try
            {
                var userDevice = new UserDevice(user.Id,device);
               
               await _userDeviceRepo.AddAsync(userDevice);
               await _userDeviceRepo.SaveChangesAsync();
                result.Succeeded= true;
            }
            catch (Exception ex)
            {
                result.Succeeded = false;
                result.ErrorMessage = ex.Message;
                throw;
            }


            return result;
        }


        public async Task<UserValidationResponse> ChangeCredintialAsync(User user, CredentialDto credential)
        {

            var result = new UserValidationResponse();
            var credentialValidation = _credentialComplexityService.IsValidCredintial(credential, user.Client);
            result.Errors = credentialValidation.Errors;
            result.Succeeded = credentialValidation.Succeeded;
            if (!result.Succeeded)
            {
                result.ValidationStatus=ValidationResponseStatus.InValidCredential;
                return result;
            }
              

            result =  IsValidUser(user,credential);

            if (!result.Succeeded && result.ValidationStatus !=ValidationResponseStatus.DeviceChanged)
                return result;

            await _userCredentialService.ExecuteInTransactionAsync(async () =>
            {

                var userCredential = new UserCredential()
                {
                    PinCode = credential.PinCode,
                    Password = credential.Password,
                    UserId = user.Id,
                };

                var savedUserCredential = await _userCredentialService.AddAsync(userCredential, user.Client);
                if (savedUserCredential !=null)
                {
                    user.PasswordHash = userCredential.Password;
                    user.PinCode = userCredential.PinCode;
                    user.ExpireAt = GetExpiaryDate(user);
                    user.LastLoginDate = DateTime.Now;
                    if(user.Client.EnableDefaultCredential || user.Client.VerifyIdentifers)
                    {
                        if(user.IsPhone.Value)
                            user.PhoneNumberConfirmed = true;
                        else
                            user.EmailConfirmed = true;

                        user.IsTempCredential = false;
                    }
                   if(!string.IsNullOrWhiteSpace(credential.BiometricHashed))
                    {
                        var hashedBiometric = Converter.Hasher.HashData(user.DeviceId+credential.BiometricHashed);
                        user.BiometricKey = hashedBiometric;
                    }      
                    if (!IsValidDevice(user,credential))
                    {
                        UpdateDeviceInfo(user, credential);
                       await AddUserDeviceAsync(user,credential);
                        result.Succeeded = true;
                        result.ValidationStatus = ValidationResponseStatus.Success;
                    }
                        

                    await base.UpdateSecurityStampAsync(user);
                }
                

            });


         
            return result;
        }
        /// <summary>
        ///  Use when pinCode is not a login model
        /// </summary>
        /// <param name="user"></param>
        /// <param name="Pincode"></param>
        /// <returns></returns>
        public async Task<UserValidationResponse> ChangePinCodeAsync(User user,string pincode)
        { 
            var result = new UserValidationResponse();
           
              var isValid= _credentialComplexityService.IsValidComplixty(user.Client?.PinCodeComplexity, pincode);
                if (!isValid)
                   {
                        result.ValidationStatus = ValidationResponseStatus.InValidCredential;
                        result.Errors.Add("Invalid Pin Format");
                   }
                else
                {
                   
                    if (Converter.Hasher.VerifyHashing(user.PinCode,pincode))
                            {
                                result.ValidationStatus = ValidationResponseStatus.CredentialExist;
                                result.Errors.Add("Pin Code Already Exist");
                            }
                    else
                        {
                            user.PinCode = Converter.Hasher.HashData(pincode);
                            await base.UpdateUserAsync(user);
                        }
                    
                }
                   

            
            result.Succeeded=result.Errors.Count>0 ? false: true;

            return result;

        }
        /// <summary>
        ///  Check  if user inactive or locked or required two factor   auth or user is null
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
    

        /// <summary>
        ///  check user locked till now or not without reseting it 
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public bool IsLocked(User user)
        {
            if (user.LockoutEnd is null)
                return false;
            else if (DateTime.Now <= user.LockoutEnd)
                return true;
            else
                return false;
        }
        public async Task<ResultValidation> DisableUser(User user)
        {
            var result = new ResultValidation();

            user.Status=Enums.Status.InActive;

          var updated=  await base.UpdateAsync(user);
            if (!updated.Succeeded)
            {
                result.Succeeded = false;
                result.AddIdentityError(updated.Errors);
                return result;
            }

            result.Succeeded = true;
            return result;

        }
        public async Task<ResultValidation> EnableUser(User user)
        {
            var result=new ResultValidation();
            user.Status = Enums.Status.Active;
            user.LockoutEnd = null;
            ClearAccessFailedCount(user);
            ClearLockedCount(user);
            ClearTwoFactorsExpirations(user);

         var updated= await base.UpdateAsync(user);

            if (!updated.Succeeded)
            {
                result.Succeeded = false;
                result.AddIdentityError(updated.Errors);
                return result;
            }

            result.Succeeded= true;
            return result;
           

        }
        public int GetCurrentUserClientId()
        {
            var value = _httpContextAccessor?.HttpContext?.User.FindFirst(StringConstants.ClaimType.ClientId)?.Value;
            return int.Parse(value);
        }
        public bool IsSuperAdmin()
        {
            return
                 _httpContextAccessor?.HttpContext?.User.FindFirst(StringConstants.ClaimType.Role)?.Value == StringConstants.Roles.SuperAdmin
                 ? true : false;
        }
        public bool  IsAuthrized(int clientId)
        {
            var currentUserInfo = GetCurrentUserInfo();
            
            if(clientId ==null || clientId==0)
                clientId=currentUserInfo.ClientIdentifier.Value;

            if (currentUserInfo.ManageClients &&
               (!currentUserInfo.ManageClientsIds.Contains(clientId) && currentUserInfo.ClientIdentifier !=clientId ))
                return false;

             else if(currentUserInfo.TempCredential.Value)
                 return false;
            else if(currentUserInfo.ClientIdentifier != clientId && !currentUserInfo.ManageClients)
                return false;
            else
                return true;
        }

        public CurrentUserInfo GetCurrentUserInfo()
        {
            var userClaims = _httpContextAccessor?.HttpContext?.User;
            return HelperFunctions.GetCurrentUserInfo(userClaims);
        }
      
        public void ClearAccessFailedCount(User user)
        {
            user.PinAccessFailedCount = 0;
            user.AccessFailedCount = 0;

        }
        public void ClearLockedCount(User user)
        {

            user.PinLockedCount = 0;
            user.PasswordLockedCount = 0;
        }
        public void ClearTwoFactorsExpirations(User user)
        {
           // user.TwoFactorLoginExpireAt = null;
            user.TwoFactorScopeExpireAt = null;
        }
       
        public async Task<User> GetUserAsync(Expression<Func<User, bool>> Criteria)
        {
            return await base.Users.Include(s => s.Client).FirstOrDefaultAsync(Criteria);
        }
        /// <summary>
        ///  Return User Will Client and  client properoties , grant types
        /// </summary>
        /// <param name="Criteria"></param>
        /// <returns></returns>
        public async Task<User?> GetUserWithAllClientInfoAsync(Expression<Func<User, bool>> Criteria)
        {
            return await base.Users
                .Include(s => s.Client)
                .Include(s => s.Client.PasswordComplexity)
                .Include(s => s.Client.PinCodeComplexity)
                .Include(s => s.Client.AllowedGrantTypes)
                .FirstOrDefaultAsync(Criteria);
        }
        public async Task<User?> GetUserByIdentifierAsync(IdentifierDto identifier)
        {
            return await base.Users.Include(s => s.Client)
                .ThenInclude(c=>c.Claims)
               .FirstOrDefaultAsync(s => s.ClientId == identifier.ClientId
               &&
               (
                 (!string.IsNullOrWhiteSpace(identifier.Email) && s.Email == identifier.Email)
                 ||
                 (!string.IsNullOrWhiteSpace(identifier.PhoneNumber) && s.PhoneNumber == identifier.PhoneNumber)
                 ||
                 (!string.IsNullOrWhiteSpace(identifier.UserName) && s.PhoneNumber == identifier.UserName)
               )
               );
        }
        public async Task<User?> GetUserWithClientScopeInfoAsync(string userId,string ScopeName)
        {
            return await base.Users
                .Include(s => s.Client)
                .ThenInclude(s => s.ClientScopes)
                 .Include(s => s.Client.PasswordComplexity)
                .Include(s => s.Client.PinCodeComplexity)
                .FirstOrDefaultAsync(u=>u.Id==userId && u.Client.ClientScopes.Any(s=>s.Scope==ScopeName));
        }
        public async Task<User?> GetUserByCredentialAsync(CredentialDto credential)
        {
            var query = base.Users.
                Include(s => s.Client)
                .Include(s=>s.Client.Claims)
                .Include(s => s.Client.PasswordComplexity)
                .Include(s => s.Client.PinCodeComplexity)
                .Include(s => s.Client.AllowedGrantTypes);

            if (!string.IsNullOrWhiteSpace(credential.Email))
            {

                if (credential.ClientId > 0)
                {
                    return await query.FirstOrDefaultAsync(s => s.ClientId == credential.ClientId &&
                     s.Email==credential.Email);
                }
                else
                {
                    return await query.FirstOrDefaultAsync(s => s.Client.ClientId == credential.ChannelName &&
                        credential.Email == s.Email);
                }
            }
                
            else if(!string.IsNullOrWhiteSpace(credential.PhoneNumber))
            {
                if (credential.ClientId > 0)
                {
                    return await query.FirstOrDefaultAsync(s => s.ClientId == credential.ClientId &&
                    s.PhoneNumber==credential.PhoneNumber);
                }
                else
                {
                    return await query.FirstOrDefaultAsync(s => s.Client.ClientId == credential.ChannelName &&
                    s.PhoneNumber == s.PhoneNumber);
                }
            }
            else
            {
                if (credential.ClientId > 0)
                {
                    return await query.FirstOrDefaultAsync(s => s.ClientId == credential.ClientId &&
                    s.UserName==credential.UserName);
                }
                else
                {
                    return await query.FirstOrDefaultAsync(s => s.Client.ClientId == credential.ChannelName &&
                   s.UserName== s.UserName);
                }
            }
           
               
        }
        public async Task<UserCredential?> SaveCredintialAsync(CredentialDto credential,string userId, Client client)
        {
            var UserCredential = new UserCredential()
            {
                PinCode = credential.PinCode,
                Password = credential.Password,
                UserId = userId,
            };
           return await _userCredentialService.AddAsync(UserCredential, client);
        }
        #region Validtions Methods
        public UserValidationResponse IsValidUser(User user, CredentialDto credential, ScopeConiguration? scopeConiguration = null)
        {
            var result = new UserValidationResponse();
            if (user is null)
            {
                result.Errors.Add("Invalid User Name Or Password");
                result.ValidationStatus = Enums.ValidationResponseStatus.InValidUserNameOrPassword;
            }
            else if (user.Status == Enums.Status.InActive)
            {
                result.ValidationStatus = Enums.ValidationResponseStatus.InActive;
                result.Errors.Add("User is in Active");
            }
            else if(user.Client.Status == ClientStatus.InActive)
            {
                result.Errors.Add($"Client in Active");
                result.ValidationStatus = Enums.ValidationResponseStatus.InActive;
            }
            else if (IsLocked(user))
            {
                result.Errors.Add($"User Locked Till:{user.LockoutEnd}");
                result.ValidationStatus = Enums.ValidationResponseStatus.Lock;
            }
            else if (!VerifyTwoFactorAuthenticationScope(user, scopeConiguration))
            {

                result.ValidationStatus = Enums.ValidationResponseStatus.RequireTwofactorAuthentication;
                result.Errors.Add("Two Factor Required");
            }
            else if (user.Client.DeviceBindingEnabled())
            {
                if (string.IsNullOrWhiteSpace(credential.DeviceId) || string.IsNullOrWhiteSpace(credential.OperatingSystem))
                {
                    result.ValidationStatus = Enums.ValidationResponseStatus.DeviceInfoRequired;
                    result.Errors.Add("Device Info Required");
                }
                else
                {
                    if (!IsValidDevice(user, credential))
                    {
                        result.ValidationStatus = Enums.ValidationResponseStatus.DeviceChanged;
                        result.Errors.Add("Invalid Device");
                       // result.Succeeded = true;
                    }
                    else
                    {
                        result.Succeeded = true;
                        result.ValidationStatus = Enums.ValidationResponseStatus.Success;
                    }

                }


            }
            else
            {
                result.Succeeded = true;
                result.ValidationStatus = Enums.ValidationResponseStatus.Success;
            }


            return result;
        }
      
        public bool IsExpired(User user)
        {
            return DateTime.UtcNow >= user.ExpireAt;
        }
        

        public async Task<bool> VerifyOTPAsync(User user, string otp, string? scopeName = null)
        {
            
            if(await _userOTPServices.VerifyOTPAsync(user, otp, scopeName))
            {
                if(!string.IsNullOrWhiteSpace(scopeName))
                     await base.UpdateAsync(user);
                return true;
            }
            else
                return false;
        }
        /// <summary>
        /// verifing Identifier with updating user
        /// </summary>
        /// <param name="user"></param>
        /// <param name="otp"></param>
        /// <param name="isPhone"></param>
        /// <returns></returns>
        public async Task<UserValidationResponse> VerifyIdentifierAsync(User user, string otp,bool isPhone)
        {
            var result=new UserValidationResponse();
            var verificationResult = await _userOTPServices.VerifyIdentifierOTPAsync(user, otp,OTBGeneratedFor.VerifingIdentifier.ToString());

            if (!verificationResult.IsValid)
            {
                result.ErrorMessage = "InValid Data";
                result.Errors.Add("InValid OTP");
                result.ValidationStatus= Enums.ValidationResponseStatus.InValidOTP;
            }
               
            else
            {
                if(verificationResult.isPhone != isPhone)
                {
                    result.ErrorMessage = "InValid Data";
                    result.Errors.Add("InValid Data");
                    result.ValidationStatus = Enums.ValidationResponseStatus.InValidData;
                    return result;
                }

                if (verificationResult.isPhone)
                    user.PhoneNumberConfirmed = true;
                else
                    user.EmailConfirmed= true;
            }
           var updated= await UpdateAsync(user);
            if(!updated.Succeeded)
            {
                result.ErrorMessage = "Error while Verifing The identifier";
                result.Errors = updated.Errors.Select(s => s.Description).ToList();
            }   
            result.Succeeded=result.Errors.Count > 0?false:true;

            return result;

        }

        public async Task<bool> ChangeUserDeviceAsync(User user, string otp,DeviceInfo device)
        {
           
            try
            {
                var IdentifierDto=new IdentifierDto();
                var verified = await VerifyOTPAsync(user, otp);
                if (verified)
                     return  await ChangeUserDeviceAsync(user, device);
                else
                    return false;
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
           
          

        }
        #endregion;
        /// <summary>
        /// Function that send OTP to user and will deptermin where should send the otp depend on the scope configuration
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="scopeName"></param>
        /// <returns></returns>
        /// 
        #region OTP Methods
        public async Task<bool> SendScopeOTPAsync(string userId, RequestScopeOTP scopOTP)
        {
            try
            {

                var user = await GetUserWithClientScopeInfoAsync(userId, scopOTP.ScopeName);
                if (user is null)
                    throw new ValidationErrorException("Invalid User");

                var scope = await _scopeServices.GetScopeConfigurationAsync(scopOTP.ScopeName);

                if (scope is null || !scope.TwoFactorEnabled)
                    throw new ValidationErrorException("Invalid Scope",ValidationResponseStatus.InValidData);

                string message = StringConstants.NotificationMessages.OTPVerficationMessageAr;

                return await _userOTPServices.SendOTPAsync(user, scopOTP.ScopeName, message, scopOTP.IsPhone);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
            
           
        public async Task<bool> SendDeviceindingOTP(User user,bool isPhone=false)
        {
            string message = StringConstants.NotificationMessages.OTPDeviceVerficationMessageAr;
            return await _userOTPServices.SendOTPAsync(user, StringConstants.NotificationMessages.GeneratedForDeviceBinding, message,isPhone);   
        }
        #endregion

        public async Task<UserValidationResponse> ResetCredentialAsync(ResetCredentialDto credential)
        {
            var result = new UserValidationResponse();
            var user = await GetUserByCredentialAsync(credential);
            if (user is null)
            {
                result.Succeeded = false;
                result.ErrorMessage = "Invalid User";
                result.ValidationStatus = ValidationResponseStatus.InValidUserNameOrPassword;
               
            }
            else
            {
                var isValid = await VerifyOTPAsync(user,credential.OTP);
                if (!isValid)
                {
                    result.Succeeded = false;
                    result.ErrorMessage = "Invalid User";
                    result.Errors.Add("Invalid OTP");
                    result.ValidationStatus = ValidationResponseStatus.InValidOTP;
                }
                else
                {
                   if(user.LockoutEnd!=null && user.Client.AllowSelfUserUnlock())
                    {
                       await EnableUser(user);
                    }
                   if(user.IsPhone !=null && user.IsPhone.Value)
                        user.PhoneNumberConfirmed= true;
                   else
                        user.EmailConfirmed= true;   
                    result = await ChangeCredintialAsync(user, credential);
                   
                        
                }
                   
            }

            return result;
        }
        public string GetCurrentUserId()
        {
            return _httpContextAccessor?.HttpContext?.User.FindFirst(StringConstants.ClaimType.UserId)?.Value;
        }
        #region Private Methods

        public void GenerateDefaultCredential(RegistrationUserDto user,Client client)
        {
            if (client.PasswordEnabled())
                user.Password = HelperFunctions.GenerateDefaultPasssowrd();
            if(client.UsePinToLogin())
                user.PinCode=user.Password;
            

        }
        private async Task<User?> IsExistsAsync(CredentialDto credential,Client client)
        {
           var clientIdentitfier=client.GetClientIdentifierType();
            User? user;
            switch (clientIdentitfier)
            {
                case Enums.ClientIdentifier.Email:
                    user = await base.Users.FirstOrDefaultAsync(s => s.ClientId == client.Id &&
                   s.Email == credential.Email);
                    break;
                case Enums.ClientIdentifier.UserName:
                    user = await base.Users.FirstOrDefaultAsync(s => s.ClientId == client.Id &&
                    s.UserName == credential.UserName); ;
                    break;
                case Enums.ClientIdentifier.PhoneNumber:
                    user = await base.Users.FirstOrDefaultAsync(s => s.ClientId==client.Id &&
                    s.PhoneNumber == credential.PhoneNumber);
                    break;
                case Enums.ClientIdentifier.EmailAndPhoneNumber:
                    user = await base.Users.FirstOrDefaultAsync(s => s.ClientId == client.Id &&
                    (s.PhoneNumber == credential.PhoneNumber
                    ||
                     s.Email == credential.Email
                     )
                    );
                    break;
                default:
                    user = null;
                    break;
            }
            return user;
        }
        private async Task<bool> ChangeUserDeviceAsync(User user,DeviceInfo device)
        {
           
            try
            {
                await _userDeviceRepo.ExecuteInTransactionAsync(async () =>
                {
                    await AddUserDeviceAsync(user, device);
                    UpdateDeviceInfo(user,device);
                    await base.UpdateAsync(user);
                });
                 return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
           
        }

        private void UpdateDeviceInfo(User user,DeviceInfo device)
        {
            user.DeviceId = device.DeviceId;
            user.OperatingSystem = device.OperatingSystem;
            user.Location = device.Location;
            if (user.Status == Status.PendingDeviceBinding)
                user.Status = Status.Active;
           // user.SetBioMetric(user.bi)
        }
       
        public bool IsValidIdentifier(IdentifierDto identifier, Client client)
        {
            var clientIdentitfier = client.GetClientIdentifierType();
            bool isvalid;
            switch (clientIdentitfier)
            {
                case Enums.ClientIdentifier.Email:
                    isvalid = HelperFunctions.IsValidEmail(identifier.Email);
                    break;

                case Enums.ClientIdentifier.UserName:
                    isvalid = HelperFunctions.IsValidUsername(identifier.UserName);
                    break;

                case Enums.ClientIdentifier.PhoneNumber:
                    isvalid = HelperFunctions.IsValidPhoneNumber(identifier.PhoneNumber);
                    break;

                case Enums.ClientIdentifier.EmailAndPhoneNumber:

                    if (identifier.isPhone)
                        isvalid = HelperFunctions.IsValidPhoneNumber(identifier.PhoneNumber);
                    else
                        isvalid = HelperFunctions.IsValidEmail(identifier.Email);
                    break;

                default:
                    isvalid = false;
                    break;
            }
            return isvalid;
        }
        /// <summary>
        /// check if device Info Is Sended right or not and required or not 
        /// </summary>
        /// <returns></returns>
        ///

       
        private DateTime? GetExpiaryDate(User user)
        {
            var expiredEvery = user.Client.CredenialExpiredEvery;
            if (expiredEvery>0)
                return DateTime.UtcNow.AddDays((double)expiredEvery);
            else
                return null;
        }
      
        private  bool VerifyTwoFactorAuthenticationScope(User user,ScopeConiguration? scopeConfiguration=null )
        {
           // var scopeConfiguration = await _scopeServices.GetScopeConfigurationAsync(scopeName);
            if (scopeConfiguration !=null && scopeConfiguration.TwoFactorEnabled)
            {
                if (user.TwoFactorScopeExpireAt is not null && DateTime.Now < user.TwoFactorScopeExpireAt)
                    return true;
                else
                    return false;
            }
            else
                return true;
        }
        public bool IsValidDevice(User user, DeviceInfo device)
        {
            if(user.Client.DeviceBindingEnabled())
            {
                if (string.IsNullOrWhiteSpace(user.DeviceId) || string.IsNullOrWhiteSpace(user.OperatingSystem))
                    return false;
                else if (user.DeviceId != device.DeviceId || user.OperatingSystem != device.OperatingSystem)
                    return false;
                else
                    return true;
            }
            else
            return true;
          
        } 
        private void EncreptUserPasswordAndPinCode(User user, CredentialDto userDto)
        {
            //var identitySettings = AppSettings.GetSection<IdentityServerSettings>(StringConstants.AppSettingsKeys.IdentityServerSettings);
            if (!string.IsNullOrWhiteSpace(userDto.Password))
                user.PasswordHash = Converter.Hasher.HashData(userDto.Password);

            if (!string.IsNullOrWhiteSpace(userDto.PinCode))
                user.PinCode = Converter.Hasher.HashData(userDto.PinCode);

        }
        private void HandlingUserClient(User user,CredentialDto credential,Client client,bool? isPhone=false)
        {            
            user.ExpireAt = client.GetPasswordExpiryDate();
            user.LockoutEnabled = client.IsLockedEnabled();
            user.TwoFactorEnabled = client.TwoFactorEnabled();
            if(!string.IsNullOrWhiteSpace(user.Email))
                user.NormalizedEmail = user.Email.Normalize();

           if(client.DefaultCredentialEnabled())
            {
                user.TwoFactorLoginExpireAt = DateTime.Now.AddMinutes(client.GetTwoFactorExpireInMinutes());
                user.IsPhone=isPhone;
                user.IsTempCredential = true;
            }
               

            EncreptUserPasswordAndPinCode(user, credential);
            if(client.Identifier != ClientIdentifier.UserName)
                SetTempUserName(user, credential, client);
           // HanldeUserClientSuffix(user,credential, client);

        }
        private void HanldeUserClientSuffix(User user,CredentialDto credential,Client client)
        {
            if (!string.IsNullOrWhiteSpace(credential.PhoneNumber))
                user.PhoneNumber = client.GetSuffixClientIdentifier(credential.PhoneNumber);


            if (!string.IsNullOrWhiteSpace(credential.UserName))
                user.UserName = client.GetSuffixClientIdentifier(credential.UserName);
            else
                SetTempUserName(user, credential, client);

            if (!string.IsNullOrWhiteSpace(credential.Email))
                user.Email = client.GetSuffixClientIdentifier(credential.Email);


        }
        private void SetTempUserName(User user,CredentialDto credential,Client client)
        {
            switch (client.GetClientIdentifierType())
            {
                case Enums.ClientIdentifier.Email:
                    user.UserName = client.GetSuffixClientIdentifier(credential.Email);
                    break;
                case Enums.ClientIdentifier.PhoneNumber:
                    user.UserName = client.GetSuffixClientIdentifier(credential.PhoneNumber);
                    break;
                case Enums.ClientIdentifier.EmailAndPhoneNumber:
                    user.UserName = client.GetSuffixClientIdentifier(credential.Email);
                    break;


            }
        }
       
      
        
        
        #endregion;

    }
}
