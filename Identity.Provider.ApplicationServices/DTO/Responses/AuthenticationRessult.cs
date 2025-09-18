using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Identity.Provider.ApplicationServices.DTO.Responses
{
    public  class AuthenticationResult
    {
       public UserSignInResult SignInResult { get; set; }
       public bool CredentialExpired { get; set; }
       public bool InActive {  get; set; }   




        


    }
}
