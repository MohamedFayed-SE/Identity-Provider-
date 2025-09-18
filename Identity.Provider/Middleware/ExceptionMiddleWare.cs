using System.Data.Common;
using System.Net;
using System.Text.Json;

using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.ExtenralProviders;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Exceptions;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace Identity.Provider.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;
        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            _env = env;
            _logger = logger;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                #region  AddSecurtiyHeaders
                //context.Response.Headers.Add("Strict-Transport-Security", "max-age=31536000; includeSubDomains"); force to Communicate  with https only
                context.Request.Headers.Add("X-Frame-Options", "Deny");
                context.Request.Headers.Add("X-Content-Type-Options", "nosniff");
                context.Request.Headers.Add("X-Xss-Protection", "1; mode=block");
                context.Request.Headers.Add("Referrer-Policy", "no-referrer");
                context.Request.Headers.Add("Content-Security-Policy", "default-src 'self'");
                #endregion;
                await _next(context);
            }
            catch (Exception ex)
            {
                string message;
                var supportId = Guid.NewGuid();
                context.Response.ContentType = "application/json";
               
                ServiceResponse<object> response = new ServiceResponse<object>();
                var exType = ex.GetType();

                if (exType == typeof(NotFoundException))
                {
                    response.Message = ex.Message;
                    response.ServiceResponseStatus = Core.Utility.Enums.ServiceResponseStatus.NotFound;
                    //response.Errors = validationErrors.Errors;
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                }
                else if (ex is ValidationErrorException validationErrors)
                {
                    response.Message = validationErrors.Message;
                    response.ServiceResponseStatus = Core.Utility.Enums.ServiceResponseStatus.ValidationError;
                    response.ValidationResponseStatus=validationErrors.ValidationResponseCode;
                    response.Errors=validationErrors.Errors;
                   
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                }
                else if(ex is DbUpdateException sqlError)
                {
                    if(IsUniqueConstraintViolation(sqlError))
                    {
                        response.Message = "Data is already exists";
                        response.ServiceResponseStatus = Core.Utility.Enums.ServiceResponseStatus.ValidationError;
                        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        _logger.LogError(sqlError.InnerException.Message);
                    }
                    else
                    {
                       
                        _logger.LogError($"{supportId}: {ex.Message}");
                        response.Message = $"Please Contact Your Admin With Support Id ({supportId})";
                        response.ServiceResponseStatus = Enums.ServiceResponseStatus.UnKnownError;
                        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    }
                   
                }
                else
                {
                    
                    _logger.LogError($"{supportId}: {ex.Message}");
                    response.Message = $"Please Contact Your Admin With Support Id ({supportId})";
                    response.ServiceResponseStatus = Enums.ServiceResponseStatus.UnKnownError;
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                   
                }



                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

                var json = JsonSerializer.Serialize(response, options);

                await context.Response.WriteAsync(json);
            }
        }
        // Helper method to check if the exception is a unique constraint violation
        private bool IsUniqueConstraintViolation(DbUpdateException ex)
        {
            if (ex.InnerException is DbException dbEx)
            {
                return dbEx.Data["HelpLink.EvtID"].ToString() == "2601" || dbEx.Data["HelpLink.EvtID"].ToString() == "2627"; 
            }
            return false;
        }
      
    }
}
