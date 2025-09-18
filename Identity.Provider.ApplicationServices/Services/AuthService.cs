
using System.Data;
using System.Dynamic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using AutoMapper;

using Identity.Provider.ApplicationServices.Customizations;
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.ExtenralProviders;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Exceptions;
using Identity.Provider.ApplicationServices.Extensions;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.ApplicationServices.Interfaces.Lookups;
using Identity.Provider.ApplicationServices.Interfaces.Notifications;
using Identity.Provider.ApplicationServices.Services.LookupsServices;
using Identity.Provider.ApplicationServices.ViewModels;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Entities.ValuObjects;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using static System.Formats.Asn1.AsnWriter;
using static Identity.Provider.Core.Utility.Enums;
using static Identity.Provider.Core.Utility.StringConstants;

namespace Identity.Provider.ApplicationServices.Services
{
    public class AuthService : IAuthService
    {
        #region Injections
        private readonly UserManagerCustomization _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly SignInManagerCustomization _signInManager;
        private readonly ILogger<AuthService> _logger;
        private readonly JwtHandler _jwtHandler;
        private readonly IClientService _clientService;
        private readonly IUserCredentialService _userCredentialService;
        private readonly IUserOTPService _userOTPServices;
        private readonly IScopeServices _scopeServices;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly INotificationService _notifiactionService;
       
        #endregion;

        public AuthService(UserManagerCustomization userManager
            , RoleManager<Role> roleManager
            , SignInManagerCustomization signInManager
            , IClientService clientService
            , IUserCredentialService userCredintialsService
            , INotificationService notifiactionService
            ,IUserOTPService userOTPServices
            , IScopeServices scopeServices
            , IHttpContextAccessor httpContextAccessor
            , ILogger<AuthService> logger
            , IMapper mapper, JwtHandler jwtHandler)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _notifiactionService = notifiactionService;
            _userOTPServices = userOTPServices;
            _logger = logger;
            _mapper = mapper;
            _jwtHandler = jwtHandler;
            _clientService = clientService;
            _scopeServices = scopeServices;
            _userCredentialService = userCredintialsService;
            _httpContextAccessor = httpContextAccessor; 


        }


        /// <summary>
        ///  DashBoard Login
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<ServiceResponse<string>> LoginAsync(LoginDto model)
        {
            try
            {
                var credentials = new CredentialDto(model.Email,model.Password, model.ClientId);
                 User user=new User();
                if(model.ClientId>0)
                    user = await _userManager.FindUserByEmailAndClientIdAsync(credentials.Email,credentials.ClientId);
                else
                    user = await _userManager.FindByEmailAsync(credentials.Email);
                if (user is null)
                    return new  ValidationErrorServiceResponse<string>("Invalid username or password",ValidationResponseStatus.InValidCredential);

              
                var login = await _signInManager.CheckPasswordSignInAsync(user, credentials.Password,false);
                if (!login.Succeeded)
                    return new ValidationErrorServiceResponse<string>("Invalid username or password", ValidationResponseStatus.InValidCredential);

                var userPermistions =  GetUserPermistions(user);

                var userRoles = await _userManager.GetRolesAsync(user);
                var role = await _roleManager.FindByNameAsync(userRoles[0]);
                if(role.Name !=Roles.SuperAdmin && role.Name!=Roles.DashBaordAdmin)
                    return new ValidationErrorServiceResponse<string>("Invalid username or password", ValidationResponseStatus.InValidCredential);

                var rolePermissions = await GetRolePermissions(role);
               
                if(userPermistions is null)
                    userPermistions=new List<string>(); 

                userPermistions.AddRange(rolePermissions);
                string result;

                if(model.ClientId==0)
                    result = _jwtHandler.GenerateToken(user,userPermistions, "IdentityAdmin_Admin");
                else
                    result = _jwtHandler.GenerateToken(user, userPermistions, role.Name);

                return new ServiceResponse<string>(result,"Success");


            }
            catch (Exception ex)
            {
                _logger.LogError($"Message:{ex.Message},InnerExceptions:{ex.InnerException}");
                throw ex;
            }

        }

        /// <summary>
        /// User Client Registration
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<ServiceResponse<string>> RegistrationAsync(RegistrationUserDto model ,bool authrized=false)
        {
            try
            {
                RegistrationUserDto result =new RegistrationUserDto();
                User createdUser =null;
                var client = await _clientService.FirstOrDefaultEntityAsync(s => s.Id == model.ClientId, new List<string> { "AllowedGrantTypes", "Claims" });
                if (client.EnableDefaultCredential && !authrized)
                    return new UnAuthrizedServiceResponse<string>();

                await _userCredentialService.ExecuteInTransactionAsync(async () =>
                {
                 
                  

                    #region check Matched Role
                    var role = await _roleManager.FindByIdAsync(model.RoleId);
                    if (role is null || role.ClientId != model.ClientId)
                        throw new ValidationErrorException("Role Does not Exist",ValidationResponseStatus.RoleExist);
                    #endregion;

                   
                     createdUser = await _userManager.CreateClientUserAsync(model,client, model.Password);
                    
                    var assignedResult = await _userManager.AddToRoleByIdAsync(createdUser, role.Id);
                       if (!assignedResult.Succeeded)
                           throw new ValidationErrorException(assignedResult.Errors.Select(s => s.Description).ToList());

                    if(client.DefaultCredentialEnabled())
                    {
                        string credential=!string.IsNullOrWhiteSpace(model.Password)?model.Password
                        :model.PinCode;
                        var sended= await _notifiactionService.SendDefualtCredentialNotificationAsync(client, createdUser.GetIdentifier(model.IsPhone), credential,model.IsPhone.Value);
                        if (!sended)
                            throw new Exception("Default Password Not Sended");
                    }
                        
                         
                     result = _mapper.Map<RegistrationUserDto>(createdUser);
                    result.RoleId = role.Id;

                });
              if(client.AutoSignIn && createdUser !=null)
                {
                    var claims =await GetUserCliamsAsync(createdUser);

                    await HandlingMutipleSessionsAsync(createdUser, claims);

                    return new SuccessServiceResponse<string>(_jwtHandler.GenerateScopeToken(claims,client.AccessTokenLifetime));
                }
              else
                return new SuccessServiceResponse<string>("User Created Successfully");


            }
            catch (ValidationErrorException ex)
            {
                _logger.LogError(ex, "An Validation error occurred in {MethodName} at {Time}.", nameof(RegistrationAsync), DateTime.UtcNow);

                throw ex;
               
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An UnHandled error occurred in {MethodName} at {Time}.", nameof(RegistrationAsync), DateTime.UtcNow);

                throw ex;
            }
        }
        public async Task<ServiceResponse<string>> GenerateScopeTokenAsync(GenerateScopeTokenDto model)
        {
            var userId = _httpContextAccessor?.HttpContext?.User.FindFirst(ClaimType.UserId)?.Value;
          

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return new ValidationErrorServiceResponse<string>("Invalid User");

            var  scope = await _scopeServices.FirstOrDefaultModelAsync(s => s.Name == model.ScopeName, new List<string> { "ApiScopeProperties", "ScopeClaims" });
            
            if (scope is null)
                return new ValidationErrorServiceResponse<string>("Invalid Scope");
            
            var  verified = await _signInManager.VerifyTwoFactorAuthenticationAsync(user, model.TwoFactorValu, scope);
                 if(!verified)
                return new ValidationErrorServiceResponse<string>("Invalid Data");

            var claims =  GetScopeCliams(user,scope);
           
            var token = _jwtHandler.GenerateScopeToken(claims, scope.Coniguration.AccessLifeTimeTokenInMinuts.Value);


            return new SuccessServiceResponse<string>(token);



        }
        public async Task<ServiceResponse<string>> ChangePinCodeAsync(PinCodeDto model)
        {
            var userId = _httpContextAccessor?.HttpContext?.User.FindFirst(StringConstants.ClaimType.UserId)?.Value;
            
            var user = await _userManager.GetUserWithAllClientInfoAsync(s=>s.Id==userId);
            if (user is null)
                return new ValidationErrorServiceResponse<string>("Invalid User");
            if (user.Client.UsePinToLogin())
                return new ValidationErrorServiceResponse<string>("Invalid Request");

            var result= await _userManager.ChangePinCodeAsync(user, model.PinCode);

            if(!result.Succeeded)
                return new ValidationErrorServiceResponse<string>(result.Errors,result.ValidationStatus);
            else
            return new SuccessServiceResponse<string>("Changed Successfully");



        }
        public async Task<ServiceResponse<string>> ResendDefaultCredentialAsync(IdentifierDto  identifier)
        {
            
            var user= await _userManager.GetUserByIdentifierAsync(identifier);

            var currentUserCliendId = _userManager.GetCurrentUserClientId();
            if(user.ClientId !=currentUserCliendId)
                return new UnAuthrizedServiceResponse<string>();

            if (!user.Client.TwoFactorEnabled())
                return new ValidationErrorServiceResponse<string>("InValid Data");
            var defaultCredential = Converter.Hasher.HashData(HelperFunctions.GenerateDefaultPasssowrd());
            if (user.Client.PasswordEnabled())
                user.PasswordHash = defaultCredential;
            if (user.Client.UsePinToLogin())
                user.PinCode = defaultCredential;
            var sended = await _notifiactionService.SendDefualtCredentialNotificationAsync(user.Client, user.GetIdentifier(identifier.isPhone), defaultCredential,identifier.isPhone);
            if (!sended)
                return new ValidationErrorServiceResponse<string>("Default Credential Not Sended");

          var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return new ValidationErrorServiceResponse<string>(result.Errors);

            return new SuccessServiceResponse<string>("Default Credential sended Successfully");
        }
        public async Task<UserSignInResult> UserSignInAsync(CredentialDto credential, CustomGrantType grantType,string? twofactorValue=null)
        {
            
            var signInResult = new UserValidationResponse();
            var user = await _userManager.GetUserByCredentialAsync(credential);
            if (user is null)
                return new UserSignInResult()
                {
                    Succeeded = false,
                    ErrorMessage = "Invalid UserName Or Password",
                    ValidationStatus=ValidationResponseStatus.InValidUserNameOrPassword,
                };

            var userClaims = new List<Claim>();
            
            if((!string.IsNullOrWhiteSpace(credential.Password) || 
               !string.IsNullOrWhiteSpace(credential.PinCode)  ||
               !string.IsNullOrWhiteSpace(credential.BiometricHashed))
               && user.Status==Status.PendingDeviceBinding
               )
              {
               user.Status = Status.Active;
              // await _userManager.UpdateAsync(user);
            }
            #region Normal Login
            if (user.Status !=Status.PendingDeviceBinding)
            {

                signInResult = await ValidateCredentialAsync(user, credential, grantType);
                
                signInResult=  await HandleSelfUnlockAsync(user,signInResult);

                if(!signInResult.Succeeded)
                {
                    if (signInResult.ValidationStatus == Enums.ValidationResponseStatus.DeviceChanged)
                        await _userManager.SendDeviceindingOTP(user);
                    else if (signInResult.ValidationStatus == ValidationResponseStatus.ChangeCredentialRequired)
                    {
                         signInResult.Succeeded = true;
                         userClaims.Add(new Claim(ClaimType.Permission, StringConstants.Policy.ChangeCredentials));
                        userClaims.Add(new Claim(ClaimType.ClientId, user.Client.Id.ToString()));
                        userClaims.Add(new Claim(ClaimType.ClientName, user.Client.ClientName));
                        string token = _jwtHandler.GenerateScopeToken(userClaims, user.Client.AccessTokenLifetime);
                         return new UserSignInResult(signInResult, token);
                       // return new UserSignInResult(signInResult);
                    }
                }
              
            }
            #endregion

            #region Device Binding
            else
            {
                if(string.IsNullOrWhiteSpace(twofactorValue))
                {
                    signInResult.Succeeded = false;
                    signInResult.ValidationStatus = ValidationResponseStatus.RequireTwofactorAuthentication;
                    signInResult.Errors.Add("two factor value is Required");
                }
                else
                {
                    if (await _userManager.ChangeUserDeviceAsync(user, twofactorValue, credential))
                        signInResult.Succeeded = true;
                    else
                    {
                        signInResult.Succeeded = false;
                        signInResult.ValidationStatus = ValidationResponseStatus.InValidOTP;
                        signInResult.ErrorMessage = "Failed";
                        signInResult.Errors.Add("Invalid OTP");
                    }
                    

                }
            }
            #endregion

            if (!signInResult.Succeeded)
            {
              return new UserSignInResult(signInResult);
            }
          else
            {
                userClaims = await HandleUserTokenAsync(user);
                string token = _jwtHandler.GenerateScopeToken(userClaims,user.Client.AccessTokenLifetime);
                return new UserSignInResult(signInResult, token);
            }
        
        }
     
        public async Task<ServiceResponse<string>> ChangeCredential(ChangeCredentialDto credential)
        {
            try
            {
               var user= await _userManager.GetUserByCredentialAsync(credential);
                if (user is null)
                    return new ValidationErrorServiceResponse<string>("InValid User Name Or Passsword", ValidationResponseStatus.InValidCredential);

               
                
                if (!_signInManager.CheckUserCredintial(user, credential))
                    return new ValidationErrorServiceResponse<string>("InValid User Name Or Passsword", ValidationResponseStatus.InValidCredential);
                var newCredintial = new CredentialDto()
                {
                    ChannelName = user.Client.ClientId,
                    Password=credential.NewPassword,
                    PinCode = credential.NewPinCode,
                    BiometricHashed = credential.BiometricHashed,
                    PhoneNumber = credential.PhoneNumber,
                    Email = credential.Email,
                    UserName=credential.UserName,
                    ClientId=credential.ClientId,
                    DeviceId=credential.DeviceId,
                    OperatingSystem=credential.OperatingSystem,
                    Location=credential.Location
                };
                var result = await _userManager.ChangeCredintialAsync(user, newCredintial);
                if (!result.Succeeded)
                    return new ValidationErrorServiceResponse<string>(result.Errors,result.ErrorMessage,result.ValidationStatus);

                return new SuccessServiceResponse<string>("Changed Successfully");
            } catch( Exception ex)
            {
               
                throw ex;
            }
           
        }
        
        public async  Task<ServiceResponse<string>> ForgetCredentialAsync(ForgetCredential forgetCredential)
        {
            var credential = forgetCredential.ToCredentialDto();
            var user = await _userManager.GetUserByCredentialAsync(forgetCredential.ToCredentialDto());

            var validationResult = _userManager.IsValidUser(user, credential);
            if (!validationResult.Succeeded && validationResult.ValidationStatus!=Enums.ValidationResponseStatus.DeviceChanged)
            {
                return new ValidationErrorServiceResponse<string>(validationResult.Errors,validationResult.ErrorMessage,validationResult.ValidationStatus);
            }
            
          var sended= await _userOTPServices.SendOTPAsync(user, StringConstants.NotificationMessages.GeneratedResetCredential,
              StringConstants.NotificationMessages.OTPVerficationMessageAr,forgetCredential.IsPhone);
            if (sended)
            {
                if(user.Client.EnableDefaultCredential)
                {
                    user.IsPhone = forgetCredential.IsPhone;
                    await _userManager.UpdateAsync(user);
                }
               
                return new SuccessServiceResponse<string>($"OTP Sended Successfully");
            }
                
            else
                return new ValidationErrorServiceResponse<string>("Error While Sending OTP");
        }
        public async Task<ServiceResponse<string>> ResetCredentialAsync(ResetCredentialDto credential)
        {
           
            var reset = await _userManager.ResetCredentialAsync(credential);
            if (reset.Succeeded)
                return new SuccessServiceResponse<string>("Credential Reset Successfully");
            else
                return new ValidationErrorServiceResponse<string>(reset.Errors,reset.ErrorMessage,reset.ValidationStatus);
        }
        public async Task<ServiceResponse<string>> RequestScopeOTPAsync(RequestScopeOTP scopeOTP)
        {

            var userId = _httpContextAccessor?.HttpContext?.User.FindFirst(StringConstants.ClaimType.UserId)?.Value;
            var  sended = await _userManager.SendScopeOTPAsync(userId,scopeOTP);
            if (sended)
                    return new SuccessServiceResponse<string>("OTP Sended Successfully");
                else
                    return new ValidationErrorServiceResponse<string>("Invalid Data");
        }
        public async Task<ServiceResponse<string>> RequestRegistrationOTP(IdentifierDto identifier)
        {
            var client = await _clientService.FirstOrDefaultEntityAsync(s => s.Id == identifier.ClientId);
            if (client is null || !client.TwoFactorEnabled())
                return new ValidationErrorServiceResponse<string>("Invalid Client");

            if (!_userManager.IsValidIdentifier(identifier, client))
                    return new ValidationErrorServiceResponse<string>("Invalid Identifier");

            var otpInfo = new OTPInfo()
            {
                GeneratedFor = StringConstants.NotificationMessages.GeneratedForRegistration,
                Message =  StringConstants.NotificationMessages.OTPVerficationMessageAr,
                Identifier =GetClientIdentifierValu(identifier,client)
            };
            var sended = await _userOTPServices.SendOTPAsync(client, otpInfo,identifier.isPhone);
            if (sended)
                return new SuccessServiceResponse<string>("OTP Sended Successfully");
            else
                return new ValidationErrorServiceResponse<string>("An Error occurred while sending OTP");




        }
        public async Task<ServiceResponse<string>> SendOTPAsync(GeneratedOTPDto model)
        {
           
            string generatedFor, message;
            bool sended = false;
            switch (model.GeneratedFor)
            {
                case OTBGeneratedFor.DeviceBinding:
                    generatedFor = NotificationMessages.GeneratedForDeviceBinding;
                    message = NotificationMessages.OTPDeviceVerficationMessageAr;
                    break;
                case OTBGeneratedFor.ResetCredential:
                    generatedFor = NotificationMessages.GeneratedResetCredential;
                    message = NotificationMessages.OTPVerficationMessageAr;
                    break;
                case OTBGeneratedFor.SelfUnlock:
                    generatedFor = NotificationMessages.GeneratedForSelfUnlock;
                    message = NotificationMessages.OTPVerficationMessageAr;
                    break;
                case OTBGeneratedFor.Registration:
                    generatedFor = NotificationMessages.GeneratedForRegistration;
                    message = NotificationMessages.OTPVerficationMessageAr;
                    break;
                case OTBGeneratedFor.VerifingIdentifier:
                    generatedFor = NotificationMessages.GeneratedForVerifingIdentifier;
                    message = NotificationMessages.OTPVerficationMessageAr;
                    break;
                default:
                    generatedFor = string.Empty;
                    message = string.Empty;
                    break;
            }
            if (model.GeneratedFor !=OTBGeneratedFor.Registration)
            {
                var user = await _userManager.GetUserByIdentifierAsync(model);
               
                if (user is null)
                    return new ValidationErrorServiceResponse<string>("Invalid User",ValidationResponseStatus.InValidCredential);
                sended = await  _userOTPServices.SendOTPAsync(user, generatedFor, message, model.isPhone);

            }
            else
            {
                var client=await _clientService.FirstOrDefaultEntityAsync(c=>c.Id==model.ClientId);
                var otpInfo = new OTPInfo()
                {
                    GeneratedFor = NotificationMessages.GeneratedForRegistration,
                    Message = NotificationMessages.OTPVerficationMessageAr,
                    Identifier = GetClientIdentifierValu(model, client)
                };
                 sended = await _userOTPServices.SendOTPAsync(client, otpInfo, model.isPhone);
            }
            if(sended)
             return new SuccessServiceResponse<string>("OTP Sended Succssfully");
            else
              return new ValidationErrorServiceResponse<string>("Somthing is Wrong while sending OTB");
        }
        public async Task<ServiceResponse<string>> ValidateOTP(IdentifierOTPDto identifierOTP)
        {
            var client = await _clientService.FirstOrDefaultEntityAsync(s => s.Id == identifierOTP.ClientId);
            if (client is null)
                return new ValidationErrorServiceResponse<string>("Invalid Client");
            if (!_userManager.IsValidIdentifier(identifierOTP, client))
                return new ValidationErrorServiceResponse<string>("Invalid Identifier",ValidationResponseStatus.InValidCredential);

            var isvalid = await _userOTPServices.VerifyOTPAsync(identifierOTP);
            if(isvalid)
                return new SuccessServiceResponse<string>("Verified Successfully");
            else
                return new ValidationErrorServiceResponse<string>("Invalid OTP", ValidationResponseStatus.InValidOTP);

        }
        public async Task<ServiceResponse<string>> SetBiomerticAsync(string biometricValu)
        {
            var userId=_httpContextAccessor?.HttpContext?.User.FindFirst(StringConstants.ClaimType.UserId)?.Value;
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return new ValidationErrorServiceResponse<string>("Invalid User");

            await  _userManager.SetBiometricAsync(user,biometricValu);
            return new SuccessServiceResponse<string>("Updated Successfully");

        }
        public async Task<ServiceResponse<string>> IsValidSessionAsync()
        {
           
            var isvalid = await _signInManager.IsValidSessionAsync();
            if (isvalid)
                return new SuccessServiceResponse<string>("Valid");
            else
                return new ValidationErrorServiceResponse<string>("Not Valid");
        }

        #region PrivateMethods
        /// <summary>
        /// Sending OTB to user to unlock him self 
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        private async Task<UserValidationResponse> HandleSelfUnlockAsync(User user, UserValidationResponse validationResponse)
        {


            if (user.Client.AllowSelfUserUnlock() && _userManager.IsLocked(user))
            {
                var sended = await _userOTPServices.SendOTPAsync(user, StringConstants.NotificationMessages.GeneratedForSelfUnlock,
                     StringConstants.NotificationMessages.OTPVerficationMessageAr, true);
                if (sended)
                {
                    string lockedMessage = user.Status == Status.InActive ? "User Lock" : $"User Lock Till  {user.LockoutEnd}";
                    return new UserValidationResponse
                    {
                        ValidationStatus = ValidationResponseStatus.Lock,
                        ErrorMessage = ValidationResponseStatus.Lock.ToString(),
                        Errors = new List<string>()
                            {
                              lockedMessage
                            }
                    };
                }
                else
                {
                    return new UserValidationResponse
                    {
                        ValidationStatus = ValidationResponseStatus.Lock,
                        ErrorMessage = ValidationResponseStatus.Lock.ToString(),
                        Errors = new List<string>()
                            {
                              "Error While Sending OTB"
                            }
                    };
                }

            }
            else
               return validationResponse;
        }

        private async Task<UserValidationResponse> ValidateCredentialAsync(User user,CredentialDto credential, CustomGrantType grantType)
        {
            var result = new ValidationResult<string>();

                switch (grantType)
            {
                case CustomGrantType.Password:
                    result.ValidationResponse = await _signInManager.PasswordSignInAsync(user, credential);
                    result.Result = CustomGrantTypes.Password;
                    break;
                case CustomGrantType.PinCode:
                    result.ValidationResponse = await _signInManager.PinSignInAsync(user, credential);
                    result.Result = CustomGrantTypes.PinCode;
                    break;
                case CustomGrantType.Biometric:
                    result.ValidationResponse = await _signInManager.BiometricSignInAsync(user, credential);
                    result.Result = CustomGrantTypes.Biometric;
                    break;
            }
            return result.ValidationResponse;
        }
        private string GetClientIdentifierValu(IdentifierDto identifierDto, Client client)
        {
            switch (client.GetClientIdentifierType())
            {

                case Enums.ClientIdentifier.Email:
                    return identifierDto.Email;

                case Enums.ClientIdentifier.PhoneNumber:
                    return identifierDto.PhoneNumber;
                case Enums.ClientIdentifier.EmailAndPhoneNumber:
                    if (identifierDto.isPhone)
                    {
                        return identifierDto.PhoneNumber;
                    }
                    else
                        return identifierDto.Email;

                default:
                    throw new Exception("Invalid Idenfitifier");
            }
        }

        /// <summary>
        /// add user and scope Permission to genrated token 
        /// </summary>
        /// <param name="user"></param>
        /// <param name="scope"></param>
        /// <returns></returns>
        private async Task<List<Claim>> HandleUserTokenAsync(User user,APiScopeDto? scope=null)
        {
          var  userClaims = await GetUserCliamsAsync(user, scope?.ScopeClaims);
            
            string scopeLifeTimeToken = scope?.Coniguration?.AccessLifeTimeTokenInSecands?.ToString();

            if (!string.IsNullOrWhiteSpace(scopeLifeTimeToken) && int.Parse(scopeLifeTimeToken) > 0)
                userClaims.Add(new Claim(StringConstants.ClaimType.AccessLifeTimeToken
                    ,scope.Coniguration.AccessLifeTimeTokenInSecands.ToString()));

            await HandlingMutipleSessionsAsync(user,userClaims);

            return userClaims;
           
        }
        private  async Task HandlingMutipleSessionsAsync(User user,List<Claim> userClaims)
        {
            if (!user.Client.AllowMultiSessions())
            {
                await HandleUserSessionAsync(user, userClaims);
            }
          
        }
        private async Task HandleUserSessionAsync(User user,List<Claim> claims,string? provider=null)
        {
            var sessionId = claims.Find(s => s.Type == StringConstants.ClaimType.SessionId)?.Value;

            await _signInManager.HandleUserSessionsAsync(user, sessionId,provider);
        }

        private async Task<List<Claim>> GetUserCliamsAsync(User user,List<string>? permisions=null)
        {
            var userRoles = await _userManager.GetRolesAsync(user);
            var role = await _roleManager.FindByNameAsync(userRoles[0]);
            var roleClaims = await GetRoleClaimsAsync(role);
            var rolePermissions = roleClaims.Where(s => s.Type == ClaimType.Permission).Select(s=>s.Value).ToList();
            var manageClientsIds=new List<string>();
           if(role.ManageClients)
            {
                manageClientsIds= roleClaims.Where(s => s.Type == ClaimType.ManageClientsIds).Select(s => s.Value).ToList();
            }
            var userPermistions = GetUserPermistions(user,permisions);
            userPermistions.AddRange(rolePermissions);

            return _jwtHandler.GetClaims(user, userPermistions,role,manageClientsIds); 
        }
        private  List<Claim> GetScopeCliams(User user,APiScopeDto scope)
        {
           var userCliams=_httpContextAccessor.HttpContext.User.Claims.ToList();

            userCliams.AddRange(scope.ScopeClaims.Select(c => new Claim(StringConstants.ClaimType.Permission, c)));
           
            return userCliams;
            //return _jwtHandler.GetScopeClaims(user, userPermistions, allowMutibleSession, sessionId);
        }
        private List<string> GetUserPermistions(User user, List<string>? permisions = null)
        {
            var userPermistions = user.Client?.Claims?.Select(s => s.Value).ToList();

            if (permisions != null && permisions.Count > 0)
                userPermistions.AddRange(permisions);

            return userPermistions;
        }
        private async Task<List<string>> GetRolePermissions(Role role)
        {
            var rolePermistions = await _roleManager.GetClaimsAsync(role);
            return rolePermistions.Select(s => s.Value).ToList();
        }
        private async Task<List<Claim>> GetRoleClaimsAsync(Role role)
        {
          var result= await _roleManager.GetClaimsAsync(role);
            return result.ToList();
        }

       


        #endregion


    }
}
