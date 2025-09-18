using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Identity.Credentials
{
    public class ChangeCredentialDto:CredentialDto
    {
        public string? NewPassword { get; set; }

        [Compare("NewPassword")]
        public string? ConfirmedNewPassword { get; set; }
        public string? NewPinCode { get; set; }

    }
}
