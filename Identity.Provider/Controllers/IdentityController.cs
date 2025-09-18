using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.ViewModels;
using Identity.Provider.Controllers.AdminDashBoard;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Identity.Provider.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    public class IdentityController : BaseController
    {
        private readonly IAuthService _authService;
        public IdentityController(IAuthService authService)
        {
            _authService = authService;
        }




        [HttpPost("Registration")]
        public async Task<IActionResult> Registration([FromBody] RegistrationUserDto user) => 
            GetAPIResponse(await _authService.RegistrationAsync(user));



        // DashBoard Login Only
       
        [HttpPost("ChangeCredentials")]
        [Authorize(Policy =StringConstants.Policy.ChangeCredentials)]
        public async Task<IActionResult> ChangeCredentials([FromBody] ChangeCredentialDto userCrendetial) =>
           GetAPIResponse(await _authService.ChangeCredential(userCrendetial));

        [HttpPost("ForgetCredential")]
        public async Task<IActionResult> ForgetCredential([FromBody] ForgetCredential userCrendetial) =>
          GetAPIResponse(await _authService.ForgetCredentialAsync(userCrendetial));
        [HttpPost("ResetCredential")]
        public async Task<IActionResult> ResetCredential([FromBody] ResetCredentialDto userCrendetial) =>
            GetAPIResponse(await _authService.ResetCredentialAsync(userCrendetial));

        [HttpPost("RequestScopeOTP")]
        [Authorize]
        public async Task<IActionResult> RequestScopeOTP([FromBody] RequestScopeOTP scopeOTP) =>
            GetAPIResponse(await _authService.RequestScopeOTPAsync(scopeOTP));

        [HttpPost("RequestRegistrationOTP")]
        public async Task<IActionResult> RequestRegistrationOTP(IdentifierDto identifier) =>
                GetAPIResponse(await _authService.RequestRegistrationOTP(identifier));

        [HttpPost("SendOTP")]
        public async Task<IActionResult> SendOTP(GeneratedOTPDto model) =>
               GetAPIResponse(await _authService.SendOTPAsync(model));
        [HttpPost("ValidateOTP")]
        public async Task<IActionResult> ValidateOTP(IdentifierOTPDto identifier) =>
              GetAPIResponse(await _authService.ValidateOTP(identifier));
        [HttpPost("IsValidSession")]
        [Authorize]
        public async Task<IActionResult> IsValidSession() =>
             GetAPIResponse(await _authService.IsValidSessionAsync());
        [HttpPost("SetBiometric")]
        [Authorize(Policy = StringConstants.Policy.SetBioMteric)]
        public async Task<IActionResult> SetBiometric([FromHeader] string biometricValu) =>
             GetAPIResponse(await _authService.SetBiomerticAsync(biometricValu));
        [HttpPost("GenerateScopeToken")]
        [Authorize]
        public async Task<IActionResult> GenerateScopeToken([FromBody] GenerateScopeTokenDto model) =>
             GetAPIResponse(await _authService.GenerateScopeTokenAsync(model));

        [HttpPost("ChangePinCode")]
        [Authorize(Policy =StringConstants.Policy.ChangePinCode)]
        public async Task<IActionResult> ChangePinCode([FromBody] PinCodeDto model) =>
             GetAPIResponse(await _authService.ChangePinCodeAsync(model));

        [HttpPost("Login")]
        public async Task<IActionResult> UserLogin(UserLoginDto model)
        {
           var result= await _authService.UserSignInAsync(model, model.grantType, model.TwoFactorValu);
            if (!result.Succeeded)
                return BadRequest(result);
            else
                return Ok(result);
        }
              




    }
}
