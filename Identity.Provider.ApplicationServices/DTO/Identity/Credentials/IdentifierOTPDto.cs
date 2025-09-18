using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Identity.Credentials
{
    public class IdentifierOTPDto:IdentifierDto
    {
        [Required]
        public string OTP {  get; set; }

        public IdentifierOTPDto()
        {
            
        }
        public IdentifierOTPDto(string email,string phoneNumber,string otp)
            :base(email,phoneNumber,otp)
        {
            OTP = otp;
        }
    }
}
