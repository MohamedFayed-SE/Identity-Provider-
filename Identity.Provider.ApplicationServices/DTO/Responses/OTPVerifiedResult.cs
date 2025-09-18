using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Responses
{
    public class OTPVerifiedResult
    {
        public bool isPhone { get; set; }
        public string Identifier { get; set; }
        public bool IsVerified { get; set; }
        public bool IsValid { get; set; }
    }
}
