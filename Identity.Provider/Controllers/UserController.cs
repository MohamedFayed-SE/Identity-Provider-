using Identity.Provider.ApplicationServices.Customizations;
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.ViewModels;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Identity.Provider.Controllers
{
    public class UserController : BaseController
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService
           )
        {
           _userService= userService;
           
        }

        [HttpPost("UpdateInfo")]
        [Authorize]
        public async Task<IActionResult> Update(UserInfoDto userInfo) => GetAPIResponse(await _userService.UpdateAsync(userInfo));
        [HttpPost("CreatePinCode")]
        [Authorize]
        public async Task<IActionResult> CreatePinCode(PinCodeDto model) => GetAPIResponse(await _userService.CreatePinCodeAsync(model));
        [HttpPost("VerifyIdentifer")]
        [Authorize(Policy = StringConstants.Policy.Authrized)]
        public async Task<IActionResult> VerifyIdentifer(VerifingIdentifierDto identifierDto)
            => GetAPIResponse(await _userService.VerifiyIdentiferAsync(identifierDto));

        [HttpPost("Create")]
        [Authorize(Policy = StringConstants.Policy.Authrized)]
        public async Task<IActionResult> CreateUser(CreateUserDto model)
           => GetAPIResponse(await _userService.CreateUserAsync(model));




















    }
}
