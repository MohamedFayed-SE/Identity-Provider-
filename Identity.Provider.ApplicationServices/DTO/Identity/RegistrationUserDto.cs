using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.ValidationAttributes;
using Identity.Provider.Core.Utility;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.ViewModels
{
    public class RegistrationUserDto:CredentialDto
    {
        [Compare("Password")]
        public string? ConfirmedPassword { get; set; }
       
        public string? FirstName { get; set; }
       
        public string? LastName { get; set; }
       
        [Required]
        public string RoleId { get; set; }
        [EnumValueValidation(typeof(UserType), ErrorMessage = "Invalid User Type.")]
        public Enums.UserType UserType { get; set; }
        public string? OTP { get; set; }
        public bool? IsPhone { get; set; }

    }
}
