using System.ComponentModel.DataAnnotations;
//

using Identity.Provider.ApplicationServices.ValidationAttributes;
using Identity.Provider.Core.Utility;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class ClientDto
    {

        public ClientDto()
        {

        }

        public int Id { get; set; }
        //[RequiredIf("ClientConfiguration.HaveVerificationLink", true,ErrorMessage = "ClientUrl is Required While having verification link")]
        [RegularExpression(
        @"^(https?|ftp):\/\/(?:([a-zA-Z0-9\-]+\.)+[a-zA-Z]{2,}|localhost|\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3})(?::\d{1,5})?(?:\/[^\s?#]*)?(?:\?[^\s#]*)?(?:#[^\s]*)?$",
        ErrorMessage = "Invalid URL format"
    )]
        public string? ClientUrl { get; set; }
        public string ClientId { get; set; }
        public string ClientName { get; set; }
        public string Description { get; set; }

        public int AccessTokenLifetime { get; set; }
        [Required]

        public bool AllowOfflineAccess { get; set; }
        [RequiredIf("AllowOfflineAccess", true, ErrorMessage = "AbsoluteRefreshTokenLifetime Is Required")]
        public int AbsoluteRefreshTokenLifetime { get; set; }
        [Required]
        public List<string> AllowedScopes { get; set; }
        public List<string>? Claims { get; set; } = new List<string>();
        public List<string>? AllowedCorsOrigins { get; set; } = new List<string>();
        public ClientConfigurationDto ClientConfiguration { get; set; }

        public string? ExpireAt { get; set; }
        [EnumValueValidation(typeof(ClientStatus), ErrorMessage = "Invalid Client Status")]
        public ClientStatus Status { get; set; }


    }
}
