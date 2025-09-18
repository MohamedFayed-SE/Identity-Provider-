using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.ValidationAttributes;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class UserLoginDto:CredentialDto
    {
        public string? TwoFactorValu { get; set; }
        [EnumValueValidation(typeof(CustomGrantType), ErrorMessage = "Invalid grantType.")]
        public CustomGrantType grantType { get; set; }
       
    }
}
