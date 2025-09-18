using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.VisualBasic;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.Responses
{
    public class ResultValidation
    {
        public List<string> Errors { get; set; }
        public bool Succeeded { get; set; }=false;
        public string ErrorMessage { get; set; }
       
        public ResultValidation()
        {
                Errors = new List<string>();
        }
        public ResultValidation(bool succeeded)
        {
           Succeeded = succeeded;
        }

        public ResultValidation(bool succeeded, List<string> errors)
        {
            Succeeded = succeeded;
            Errors = errors;
        }
        public ResultValidation(bool succeeded, string errorMessage)
        {
            Succeeded = succeeded;
            ErrorMessage = errorMessage;
        }
        public ResultValidation(IEnumerable<IdentityError> errors)
        {
            Succeeded = false;
            Errors = errors.Select(s=>s.Description).ToList();
        }

        public void AddIdentityError(IEnumerable<IdentityError> errors)
        {
            Errors = errors.Select(s => s.Description).ToList();
        }



    }
}
