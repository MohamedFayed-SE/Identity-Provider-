using Identity.Provider.ApplicationServices.DTO.Filtration;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.Core.Entities;

namespace Identity.Provider.ApplicationServices.Interfaces
{
    public interface IUserService
    {
        Task<ServiceResponse<string>> EnableUserAsync(string UserId);
        Task<ServiceResponse<string>> DisabUserAsync(string UserId);
        Task<ServiceResponse<string>> UpdateAsync(UserInfoDto userInfo);
        Task<ServiceResponse<FiltertationResponse<List<UserDto>>>> GetAllAsync(UserFiltrationDto filtrationDto);
        Task<ServiceResponse<string>> CreateUsersAsync(List<CreateUserDto> users);
        Task<ServiceResponse<string>> CreatePinCodeAsync(PinCodeDto model);
        Task<ServiceResponse<string>> VerifiyIdentiferAsync(VerifingIdentifierDto identifier);
        Task<ServiceResponse<string>> CreateUserAsync(CreateUserDto model);
        Task<ServiceResponse<string>> CreateAdminUserAsync(CreateClientAdminUserDTo model);

    }
}