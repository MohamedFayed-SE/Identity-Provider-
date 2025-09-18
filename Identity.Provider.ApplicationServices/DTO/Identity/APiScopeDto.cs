using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//
//
using Identity.Provider.ApplicationServices.ValidationAttributes;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class APiScopeDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public List<string> ScopeClaims { get; set; }=new List<string>(); // The Claims That Will be added to user when login with this scope
        public ScopeConiguration Coniguration { get; set; }
    }

    public class ScopeConiguration:TwoFactorDto
    {
        [RequiredIf("TwoFactorEnabled",true,ErrorMessage = "AccessLifeTimeToken Required If TwoFactorEnabled")]
        public int? AccessLifeTimeTokenInMinuts { get; set; }
        public int? AccessLifeTimeTokenInSecands => AccessLifeTimeTokenInMinuts.HasValue ? AccessLifeTimeTokenInMinuts.Value * 60 :0;
        //[RequiredIf("TwoFactorEnabled", true, ErrorMessage = "OTP Expiration Required If TwoFactorEnabled")]
        public int? OTPExpirationInMinuts { get; set; }

        public ScopeConiguration()
        {
           
                   
        }

        

        

    }

}
