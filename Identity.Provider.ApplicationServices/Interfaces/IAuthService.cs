using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.ViewModels;
using Identity.Provider.Core.Entities;
using Microsoft.AspNetCore.Identity;
using static Identity.Provider.Core.Utility.Enums;
namespace Identity.Provider.ApplicationServices.Interfaces
{
    public interface IAuthService
    {
        Task<ServiceResponse<string>> LoginAsync(LoginDto model);
        Task<ServiceResponse<string>> RegistrationAsync(RegistrationUserDto model, bool authrized = false);
        Task<UserSignInResult> UserSignInAsync(CredentialDto credential, CustomGrantType grantType, string? twofactorValue = null);
        Task<ServiceResponse<string>> ChangeCredential(ChangeCredentialDto credential);
        Task<ServiceResponse<string>> ForgetCredentialAsync(ForgetCredential credential);
        Task<ServiceResponse<string>> ResetCredentialAsync(ResetCredentialDto credential);
        Task<ServiceResponse<string>> RequestScopeOTPAsync(RequestScopeOTP scopeOTP);
        Task<ServiceResponse<string>> RequestRegistrationOTP(IdentifierDto identifier);
        Task<ServiceResponse<string>> SendOTPAsync(GeneratedOTPDto model);
        Task<ServiceResponse<string>> ValidateOTP(IdentifierOTPDto identifierOTP);
        Task<ServiceResponse<string>> SetBiomerticAsync(string biometricValu);
        Task<ServiceResponse<string>> GenerateScopeTokenAsync(GenerateScopeTokenDto model);
        Task<ServiceResponse<string>> IsValidSessionAsync();
        Task<ServiceResponse<string>> ChangePinCodeAsync(PinCodeDto model);

        Task<ServiceResponse<string>> ResendDefaultCredentialAsync(IdentifierDto identifier);







    }
}
