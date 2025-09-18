using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Responses
{
    public class ValidationResult<T>
    {
        public T Result { get; set; }
        public UserValidationResponse ValidationResponse { get; set; }
        public ValidationResult()
        {
            
        }
       
    }
}
