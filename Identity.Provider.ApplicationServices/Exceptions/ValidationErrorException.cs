using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;
using static Identity.Provider.Core.Utility.Enums;
namespace Identity.Provider.ApplicationServices.Exceptions
{
    public class ValidationErrorException:Exception
    {
        public ValidationErrorException() : base("One or more validation failures have occurred.")
        {
            Errors = new List<string>();
        }
        public ValidationErrorException(string errorMessage)
            :this()
        {
            Errors.Add(errorMessage);
        }
        public ValidationResponseStatus ValidationResponseCode { get; set; }
        public List<string> Errors { get; }

        public ValidationErrorException(string errorMessage, ValidationResponseStatus validationResponseCode):base(errorMessage) 
        {
            ValidationResponseCode = validationResponseCode;
        }
        //public ValidationErrorException(string errorMessage) : base(errorMessage)
        //{
           
        //}
        public ValidationErrorException(IEnumerable<ValidationFailure> failures)
            : this()
        {
            foreach (var failure in failures)
            {
                Errors.Add(failure.ErrorMessage);
            }
        }
        public ValidationErrorException(IEnumerable<ValidationFailure> failures, ValidationResponseStatus validationResponseCode)
           : this()
        {
            foreach (var failure in failures)
            {
                Errors.Add(failure.ErrorMessage);
            }
            ValidationResponseCode = validationResponseCode;
        }
        public ValidationErrorException(IEnumerable<IdentityError> failures)
         : this()
        {
            Errors = failures.Select(s => s.Description).ToList();
            ValidationResponseCode = ValidationResponseStatus.InValidData;
        }
        public ValidationErrorException(IEnumerable<IdentityError> failures, ValidationResponseStatus validationResponseCode)
          : this()
        {
            Errors = failures.Select(s => s.Description).ToList();
            ValidationResponseCode = validationResponseCode;
        }
        public ValidationErrorException(List<string> errors)
           : this()
        {
            Errors=errors;
            ValidationResponseCode = ValidationResponseStatus.InValidData;
        }

    }
}
