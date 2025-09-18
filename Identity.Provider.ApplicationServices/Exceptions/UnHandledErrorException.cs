using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Identity.Provider.ApplicationServices.Exceptions
{
    public class UnHandledErrorException : Exception
    {
        public UnHandledErrorException(string errorMessage,string innerExceptions)
            :base($"Message:{errorMessage} InnerException:{innerExceptions}") 
        { }
      
        public UnHandledErrorException(IEnumerable<IdentityError> errors)
          : base("IdentityErrors:"+string.Join(',', errors.Select(s => $"{s.Code}:{s.Description}")))
        {

        }



    }
}
