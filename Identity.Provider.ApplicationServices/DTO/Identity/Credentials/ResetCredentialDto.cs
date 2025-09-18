using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Identity.Credentials
{
    public class ResetCredentialDto:CredentialDto
    {
        [Required]
        public string OTP { get; set; }
        [Compare("Password")]
        public string? ConfirmedNewPassword { get; set; }
    }
}
