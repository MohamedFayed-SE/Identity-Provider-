using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.ValidationAttributes;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class VerifingIdentifierDto
    {
        //[RequiredIf("isPhone", true, ErrorMessage = "Email Is Required")]
        //public string? Email { get; set; }
        //[RequiredIf("isPhone",true,ErrorMessage = "PhoneNumber is Required")]
        //public string? PhoneNumber { get; set; }
        public bool isPhone { get; set; }
        [Required]
        public string OTP { get; set; }

    }
}
