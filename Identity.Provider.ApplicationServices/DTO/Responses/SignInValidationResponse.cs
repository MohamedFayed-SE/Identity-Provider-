using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.Responses
{
    public class UserValidationResponse:ResultValidation
    {
        public ValidationResponseStatus ValidationStatus { get; set; }=ValidationResponseStatus.Success;
        public UserValidationResponse(bool succeded,List<string> errors)
            :base(succeded, errors) 
        {
                
        }
        public UserValidationResponse(bool succeded)
        {
            Succeeded = succeded;    
        }
        public UserValidationResponse()
        {
                
        }
    }
}
