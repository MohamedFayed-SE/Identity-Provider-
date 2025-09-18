using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Responses
{
    public class UserSignInResult: UserValidationResponse
    {
        public string Token { get; set; }

        public UserSignInResult()
        {
            
        }
        public UserSignInResult(UserValidationResponse validationResponse)
        {
             Succeeded = validationResponse.Succeeded;
            ErrorMessage =!string.IsNullOrWhiteSpace(validationResponse.ErrorMessage)?validationResponse.ErrorMessage: validationResponse.ValidationStatus.ToString();
            Errors = validationResponse.Errors;
            ValidationStatus = validationResponse.ValidationStatus;

        }
        public UserSignInResult(UserValidationResponse validationResponse,string token)
            :this(validationResponse) 
        {
           
            Token = token;  
        }
    }
}
