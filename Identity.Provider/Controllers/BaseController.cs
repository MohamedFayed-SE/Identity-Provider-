using System.Net;
using Azure;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        protected IActionResult GetAPIResponse<T>(ServiceResponse<T> serviceResult) where T : class
        {
            var result = GetResponseResult(serviceResult);
            return serviceResult.ServiceResponseStatus switch
            {
                ServiceResponseStatus.Success => Ok(result),
                ServiceResponseStatus.ValidationError => BadRequest(result),
                ServiceResponseStatus.UnKnownError => StatusCode((int)HttpStatusCode.InternalServerError),
                ServiceResponseStatus.NotFound => NotFound(result),
                ServiceResponseStatus.UnAuthrized => Unauthorized(result),
                _ => BadRequest(result)
            };
        }
        ServiceResponse<T> GetResponseResult<T>(ServiceResponse<T> serviceResult) where T : class
        {
            return new ServiceResponse<T>
            {
                Data = serviceResult.Data,
                Message = serviceResult.Message,
                ServiceResponseStatus=serviceResult.ServiceResponseStatus,
                Errors = serviceResult.Errors,
                Succeeded = serviceResult.Succeeded,
                ValidationResponseStatus=serviceResult.ValidationResponseStatus,
            };
        }
    }
}
