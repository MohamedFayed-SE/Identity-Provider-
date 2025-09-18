using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Identity.Provider.ApplicationServices.DTO;
using System.Data;
using Identity.Provider.ApplicationServices.DTO.Responses;
using static Identity.Provider.Core.Utility.Enums;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.Core.Interfaces;
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.ApplicationServices.Interfaces.Lookups;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Model;

namespace Identity.Provider.ApplicationServices.Customizations
{
    public class SignInManagerCustomization:SignInManager<User>
    {
        private readonly IClientService _clientService;
        private readonly IPolicyService _policyService;
        private readonly IGenericRepository<IdentityUserToken<string>,string> _usertTokens;
        private readonly UserManagerCustomization _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
         

        public SignInManagerCustomization(UserManagerCustomization userManager
            , IHttpContextAccessor contextAccessor, IUserClaimsPrincipalFactory<User> claimsFactory
            , IOptions<IdentityOptions> options, 
            ILogger<SignInManager<User>> logger
            , IHttpContextAccessor httpContextAccessor
            , IGenericRepository<IdentityUserToken<string>,string> usertTokens
            , IPolicyService policyService
            , IClientService clientService
            , IAuthenticationSchemeProvider schemes, IUserConfirmation<User> userConfirmation)
       : base(userManager, contextAccessor, claimsFactory, options, logger, schemes,userConfirmation)
        {
            _clientService = clientService;
            _policyService = policyService;
            _userManager = userManager;
            _usertTokens = usertTokens;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task <UserValidationResponse> PinSignInAsync(User user,CredentialDto credential, ScopeConiguration? scopeConfigration=null)
        {
            var canAuth=  CanAuthenticated(user, credential,scopeConfigration);
            if(canAuth.Succeeded)
            {
                LockHandler(user);

                if (!IsValidPinCode(user, credential.PinCode))
                {
                    canAuth.Succeeded = false;
                    canAuth.ValidationStatus=Enums.ValidationResponseStatus.InValidUserNameOrPassword;
                    canAuth.Errors.Add("Invalid UserName And Password");

                    user.PinAccessFailedCount++;
                   await ApplyClientPolicyAsync(user);
                   

                }
                else
                {
                    _userManager.ClearAccessFailedCount(user);
                     _userManager.ClearLockedCount(user);
                     _userManager.ClearTwoFactorsExpirations(user);
                    // first time login with default credential

                    HandlingUserAfterLogin(user, credential, canAuth);
                   
                   



                }
            }
            
            await _userManager.UpdateAsync(user);

            return canAuth;
        }
        public async Task<UserValidationResponse> BiometricSignInAsync(User user, CredentialDto credential, ScopeConiguration? scopeConfigration=null)
        {
            var canAuth = CanAuthenticated(user, credential, scopeConfigration);
            if (canAuth.Succeeded)
            {
                LockHandler(user);

                if (!IsValidBiometric(user, credential))
                {
                    canAuth.Succeeded = false;
                    canAuth.ValidationStatus = Enums.ValidationResponseStatus.InValidUserNameOrPassword;
                    canAuth.Errors.Add("Invalid Biometric");

                    user.PinAccessFailedCount++;
                    await ApplyClientPolicyAsync(user);


                }
                else
                {
                    _userManager.ClearAccessFailedCount(user);
                    _userManager.ClearLockedCount(user);
                    _userManager.ClearTwoFactorsExpirations(user);
                    // first time login with default credential
                    HandlingUserAfterLogin(user, credential, canAuth);




                }
            }

            await _userManager.UpdateAsync(user);

            return canAuth;
        }

       
        public  override Task<SignInResult> CheckPasswordSignInAsync(User user, string password, bool lockoutOnFailure)
        {
            var  isvalid = IsValidPassword(user,password);
            if (isvalid)
               return Task.FromResult(SignInResult.Success);
            else
               return Task.FromResult(SignInResult.Failed);

        }
        public async Task<UserValidationResponse> PasswordSignInAsync(User user,CredentialDto credential,ScopeConiguration? scopeConfigration = null)
        {
            var canAuth =  CanAuthenticated(user,credential, scopeConfigration);
            if (canAuth.Succeeded)
            {
                LockHandler(user);

                if (!IsValidPassword(user, credential.Password))
                {
                    canAuth.Succeeded = false;
                    canAuth.ValidationStatus = Enums.ValidationResponseStatus.InValidUserNameOrPassword;
                    canAuth.Errors.Add("Invalid UserName And Password");

                    user.AccessFailedCount++;
                    await ApplyClientPolicyAsync(user);


                }
                else
                {
                   _userManager.ClearAccessFailedCount(user);
                   _userManager.ClearLockedCount(user);
                   _userManager.ClearTwoFactorsExpirations(user);

                    HandlingUserAfterLogin(user, credential, canAuth);


                }
            }
            await _userManager.UpdateAsync(user);

            return canAuth;
        }
        /// <summary>
        ///  this function make to verify on all types of two factors authentication  
        /// </summary>
        /// <param name="user"></param>
        /// <param name="twoFactorValue"></param>
        /// <param name="scopeConfigurations"></param>
        /// <returns></returns>
        public async Task<bool> VerifyTwoFactorAuthenticationAsync(User user, string twoFactorValue, APiScopeDto scope)
        {
            bool result= true;
            if (scope.Coniguration.TwoFactorEnabled)
            {
                switch (scope.Coniguration.twoFactorAuthType)
                {
                    case Enums.TwoFactorAuthType.SMS:
                    case Enums.TwoFactorAuthType.Email:
                        result= await _userManager.VerifyOTPAsync(user, twoFactorValue,scope.Name);
                        break;
                    case Enums.TwoFactorAuthType.PinCode:
                        result= await VerifyOnTwoFactorAutenticationAsync(user, twoFactorValue, isPinCode: true);
                        break;
                    case Enums.TwoFactorAuthType.Biometric:
                        result= await VerifyOnTwoFactorAutenticationAsync(user, twoFactorValue);
                        break;

                }
            }
            return result;


        }
        /// <summary>
        ///  check if Credintial meet the saved Credintial in Db or not  in grant Type
        /// </summary>
        /// <param name="user"></param>
        /// <param name="credential"></param>
        /// <returns></returns>
        public bool CheckUserCredintial(User user,CredentialDto credential)
        {
            var result = false;
            if (!string.IsNullOrWhiteSpace(user.PinCode) && !IsValidPinCode(user, credential.PinCode))
                return false;

            if (!string.IsNullOrWhiteSpace(user.PasswordHash) && !IsValidPassword(user, credential.Password))
                return false;

            return true;


        }
        /// <summary>
        ///  Revoc Old Session if exists and add new One
        /// </summary>
        /// <param name="user"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task HandleUserSessionsAsync(User user,string sessionId,string? provide=null)
        {
            try
            {
                var loginProvider=string.IsNullOrWhiteSpace(provide)?user.Client.ClientId:provide;
                var userToken = await _usertTokens.FindByAsync(s => s.UserId == user.Id);
                if (userToken != null)
                    await _usertTokens.DeleteAsync(userToken);
                var newSession = new IdentityUserToken<string>()
                {
                    UserId = user.Id,
                    Name = loginProvider,
                    LoginProvider = loginProvider,
                    Value = sessionId 
                };

                await _usertTokens.AddAsync(newSession);
                await _usertTokens.SaveChangesAsync();
                //_httpContextAccessor.HttpContext.Response.Cookies.Append("sessionId", newSession.Value, new CookieOptions
                //{
                //    Secure = true,
                //    Expires = DateTime.UtcNow.AddSeconds(user.Client.AccessTokenLifetime)
                //});
            } catch (Exception ex) 
            {
                throw ex;
            }
           
         }
        public async Task<bool> IsValidSessionAsync()
        {
            try
            {
                var allowMultiSession = _httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault(s => s.Type == StringConstants.ClaimType.AllowMultipleSessions)?.Value;
                var TokenUserId = _httpContextAccessor?.HttpContext?.User.FindFirst(StringConstants.ClaimType.UserId)?.Value;
                var userId = _httpContextAccessor.HttpContext.Request.Headers[StringConstants.ClaimType.UserId].ToString();
                if (string.IsNullOrWhiteSpace(userId) || TokenUserId != userId)
                    return false;

                if (bool.Parse(allowMultiSession))
                    return true;
                else
                {
                    var sessionId = _httpContextAccessor?.HttpContext?.User.Claims?.FirstOrDefault(s => s.Type == StringConstants.ClaimType.SessionId).Value;
                    var userToken = await _usertTokens.IsExsistAsync(s => s.Value == sessionId);
                    if (userToken)
                        return true;
                    else
                        return false;
                }
                
               
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        /// <summary>
        ///  this is check on sened credential in case 2fa is required to compare between the sended value in 2fa and 
        ///  the saved in db
        /// </summary>
        /// <param name="user"></param>
        /// <param name="twofactorValue"></param>
        /// <returns></returns>
        #region PrivateMthods
        private bool IsValidPinCode(User user, string pinCode)
        {
            var identitySettings = AppSettings.GetSection<IdentityServerSettings>(StringConstants.AppSettingsKeys.IdentityServerSettings);
             return  Converter.Hasher.VerifyHashing(user.PinCode,pinCode);
           
        }
       
        private async Task<bool> VerifyOnTwoFactorAutenticationAsync(User user, string twofactorValue, bool isPinCode = false)
        {
            bool verified = false;
            if (isPinCode)
                verified = IsValidPinCode(user, twofactorValue);
            else
                verified = IsValidBiometric(user, twofactorValue);

            if (!verified)
                return false;
            var expirationDuration = AppSettings.GetSection<IdentityServerSettings>(StringConstants.AppSettingsKeys.IdentityServerSettings).OTPDurantionInMinuts;
            user.TwoFactorScopeExpireAt = DateTime.Now.AddMinutes(expirationDuration);
            await _userManager.UpdateAsync(user);
            return true;
        }

        private bool IsValidPassword(User user, string password)
        {
             return Converter.Hasher.VerifyHashing(user.PasswordHash, password);
        }
        private bool IsValidBiometric(User user, string biomtericValu)
        {
            string combinedBiometric =biomtericValu+user.DeviceId;
            return Converter.Hasher.VerifyHashing(user.BiometricKey, combinedBiometric);

        }
        private bool IsValidBiometric(User user, CredentialDto credential)
        {
            string combinedBiometric = credential.DeviceId+credential.BiometricHashed;
            return Converter.Hasher.VerifyHashing(user.BiometricKey, combinedBiometric);

        }
        private  void ApplyClientPolicyLockHandler(User user,PolicyActionDto policyActions)
        {
            var numberOfLocked = user.PinLockedCount + user.PasswordLockedCount;
            var actionOrder=policyActions.Actions.FirstOrDefault(s=>numberOfLocked <=s.Order);
            var numberOfAttempedFailed = user.PinAccessFailedCount + user.AccessFailedCount;

            if (actionOrder is null)
            {
                user.Status = Enums.Status.InActive;
                return; 
            }
            else if(actionOrder.ChangeStatus && numberOfAttempedFailed >= actionOrder.NumberOfAttempedFailed)
            {
                user.Status = Enums.Status.InActive;
            }
                
           
            if (numberOfAttempedFailed >= actionOrder.NumberOfAttempedFailed)
            {
                user.LockoutEnabled=true;
                user.LockoutEnd = DateTime.Now.AddMinutes(actionOrder.DurationInMinutes);
                user.PinLockedCount++;
            }
           
            
        }
        private  void LockHandler(User user)
        {
            if (user.LockoutEnd is not null && DateTime.Now > user.LockoutEnd)
            {
                user.LockoutEnd = null;
               _userManager.ClearAccessFailedCount(user);
            }
        }
        /// <summary>
        /// use it to handling data after verfied the credential
        /// </summary>
        /// <param name="user"></param>
        /// <param name="credential"></param>
        /// <param name="canAuth"></param>
        /// <param name=""></param>
        private void HandlingUserAfterLogin(User user,CredentialDto credential, UserValidationResponse canAuth)
        {
            // first time login
            if (user.LastLoginDate is null && user.Client.DefaultCredentialEnabled())
            {
                canAuth.Succeeded = false;
                canAuth.Errors.Add("Please Change Your Credential");
                canAuth.ValidationStatus = ValidationResponseStatus.ChangeCredentialRequired;
                user.LastLoginDate = DateTime.Now;
                if (user.IsPhone.Value)
                    user.PhoneNumberConfirmed = true;
                else
                    user.EmailConfirmed = true;
            }
            else
            {
               
                if (!_userManager.IsValidDevice(user, credential))
                {
                    user.Status = Status.PendingDeviceBinding;
                    canAuth.Succeeded = false;
                }
                else
                    user.LastLoginDate = DateTime.Now;
            }
        }

        private  UserValidationResponse CanAuthenticated(User user,CredentialDto credential,ScopeConiguration? scopeConiguration)
        {
            var userValidation= _userManager.IsValidUser(user, credential, scopeConiguration); 
          
            if(userValidation.ValidationStatus==ValidationResponseStatus.DeviceChanged && userValidation.Errors.Count==1)
            {
                userValidation.Succeeded = true;
                userValidation.Errors.Clear();
            }
               

            if(!userValidation.Succeeded)
            {
                return userValidation;
            }
            if (user.Client.IsExpired())
            {
                userValidation.Errors.Add("Client Expired");
                userValidation.ValidationStatus = ValidationResponseStatus.ClientExpired;
            }
            else if (_userManager.IsExpired(user))
            {
                userValidation.Errors.Add("User Expired");
                userValidation.ValidationStatus = ValidationResponseStatus.ExpiredCredential;
            }
            // first time login with temp password
            else if (user.Client.EnableDefaultCredential && 
                 DateTime.Now>=user.TwoFactorLoginExpireAt && (user.LastLoginDate is null || user.IsTempCredential.Value))
            { 
                userValidation.Errors.Add("Default Credential Expired");
                userValidation.ValidationStatus= ValidationResponseStatus.ExpiredCredential;
            }
            
            //else if (user.Client.DefaultCredentialEnabled() 
            //    && user.IsTempCredential.Value && user.LastLoginDate is not null)
            //{
            //    userValidation.Errors.Add("Cannot login with temp credential again please reset your Credentials");
            //    userValidation.ValidationStatus = ValidationResponseStatus.ChangeCredentialRequired;
            //}
            else if(user.Client.VerifyIdentifers)
            {
                CheckVerficationIdentifiers(user, credential, userValidation);
            }
            

            userValidation.Succeeded = userValidation.Errors.Count > 0 ? false : true;

            return userValidation;
          

        }
        private async Task ApplyClientPolicyAsync(User user)
        {
            
            if (user.Client.PolicyId.HasValue && user.Client.PolicyId > 0)
            {
                var policyActions = await _policyService.GetPolicyActionsAsyncById(user.Client.PolicyId.Value);
                ApplyClientPolicyLockHandler(user, policyActions);

            }
        }
        private void CheckVerficationIdentifiers(User user,CredentialDto credential,UserValidationResponse userValidation)
        {
            if (user.Client.DefaultCredentialEnabled())
            {
                #region First Time Login
                if (user.LastLoginDate is null)
                {
                    if (user.IsPhone.Value && !string.IsNullOrWhiteSpace(credential.Email))
                    {
                        userValidation.Errors.Add("Cannot login with not verified Email");
                        userValidation.ValidationStatus = ValidationResponseStatus.NotVerifiedIdentifier;
                    }
                    else if (!user.IsPhone.Value && !string.IsNullOrWhiteSpace(credential.PhoneNumber))
                    {
                        userValidation.Errors.Add("Cannot login with not verified phone number");
                        userValidation.ValidationStatus = ValidationResponseStatus.NotVerifiedIdentifier;
                    }
                }
                #endregion
                else
                {
                    if (!IsVerfiredIdentifier(user, credential))
                    {
                        userValidation.Errors.Add("Cannot login with not verified Identifier");
                        userValidation.ValidationStatus = ValidationResponseStatus.NotVerifiedIdentifier;
                    }
                }
            }
            else
            {
                if (!IsVerfiredIdentifier(user,credential))
                {
                    userValidation.Errors.Add("Cannot login with not verified Identifier");
                    userValidation.ValidationStatus = ValidationResponseStatus.NotVerifiedIdentifier;
                }
              
            }
        }

        public bool IsVerfiredIdentifier(User user ,CredentialDto credential)
        {
            if (!user.EmailConfirmed && !string.IsNullOrWhiteSpace(credential.Email))
            {
                return false;
            }
            else if (!user.PhoneNumberConfirmed && !string.IsNullOrWhiteSpace(credential.PhoneNumber))
            {
                return false;
            }
            else
                return true;
        }
        

        #endregion



       


    }

}
