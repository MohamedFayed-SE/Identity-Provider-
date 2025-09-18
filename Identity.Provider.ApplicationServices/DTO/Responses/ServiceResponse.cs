using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Identity;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.Responses
{
    public class ServiceResponse<T>
    {
        public ServiceResponse()
    {

    }
    public ServiceResponse(T data, string message = null)
    {
        Succeeded = true;
        Message = message;
        Data = data;
    }
    public ServiceResponse(string errorMessage)
    {
        Succeeded = false;
        Errors = new List<string>() { errorMessage };
    }
    public bool Succeeded { get; set; }
    public string Message { get; set; }
    public ServiceResponseStatus ServiceResponseStatus { get; set; }
    public ValidationResponseStatus? ValidationResponseStatus { get; set; }
        public List<string> Errors { get; set; }
    public T Data { get; set; }
}
public class SuccessServiceResponse<T> : ServiceResponse<T>
{
    public SuccessServiceResponse(T data)
    {
        Succeeded = true;
        ServiceResponseStatus = ServiceResponseStatus.Success;
        ValidationResponseStatus = Enums.ValidationResponseStatus.Success;
        Data = data;
    }
    public SuccessServiceResponse(T data, string message = null)
    {
        Succeeded = true;
        Message = message;
        ServiceResponseStatus = ServiceResponseStatus.Success;
        ValidationResponseStatus = Enums.ValidationResponseStatus.Success;
        Data = data;
    }
}
public class ValidationErrorServiceResponse<T> : ServiceResponse<T>
{
     
    public ValidationErrorServiceResponse()
    {
        Succeeded = false;
        ServiceResponseStatus = ServiceResponseStatus.ValidationError;
        Message = "One or more validation failures have occurred.";
    }
       
        
        public ValidationErrorServiceResponse(string errorMessage, ValidationResponseStatus? validationResponseCode=null)
        {
            Succeeded = false;
            ServiceResponseStatus = ServiceResponseStatus.ValidationError;
            Message = errorMessage;
            ValidationResponseStatus = validationResponseCode??Enums.ValidationResponseStatus.InValidData;
        }
        
        public ValidationErrorServiceResponse(List<string> errorMessages, ValidationResponseStatus? validationResponseCode=null)
           : this()
        {

            Errors = errorMessages;
            ValidationResponseStatus = validationResponseCode ?? Enums.ValidationResponseStatus.InValidData;
        }

        public ValidationErrorServiceResponse(List<string> errorMessages,string exceptionMessage, ValidationResponseStatus? validationResponseCode=null)
        {
            Succeeded = false;
            ServiceResponseStatus = ServiceResponseStatus.ValidationError;
            Errors = errorMessages;
            Message = exceptionMessage;
            ValidationResponseStatus=validationResponseCode??Enums.ValidationResponseStatus.InValidData;
        }
        public ValidationErrorServiceResponse(IEnumerable<IdentityError> errorMessages, string? exceptionMessage=null, ValidationResponseStatus? validationResponseCode = null)
        {
            Succeeded = false;
            ServiceResponseStatus = ServiceResponseStatus.ValidationError;
            Errors = errorMessages.Select(s=>s.Description).ToList();
            Message = exceptionMessage;
        }
       
    }

public class SavingErrorServiceResponse<T> : ServiceResponse<T>
{
    public SavingErrorServiceResponse(string errorMessage)
    {
        Succeeded = false;
        ServiceResponseStatus = ServiceResponseStatus.SavingError;
        Errors = new List<string>() { errorMessage };
    }
}
public class NotFoundServiceResponse<T> : ServiceResponse<T>
{
    public NotFoundServiceResponse(string errorMessage)
    {
        Succeeded = false;
        ServiceResponseStatus = ServiceResponseStatus.NotFound;
        Errors = new List<string>() { errorMessage };
    }
}
    public class UnAuthrizedServiceResponse<T> : ServiceResponse<T>
    {
        public UnAuthrizedServiceResponse()
        {
            Succeeded=false;
            ServiceResponseStatus=ServiceResponseStatus.UnAuthrized;
            Message = "Un Authrized";
        }
        public UnAuthrizedServiceResponse(string errorMessage)
        {
            Succeeded = false;
            ServiceResponseStatus = ServiceResponseStatus.NotFound;
            Errors = new List<string>() { errorMessage };
        }
    }
}
