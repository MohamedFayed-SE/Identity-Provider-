
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.Core.Utility;

namespace Identity.Provider.Middleware
{
    public class CoreValidationMiddleware : IMiddleware
    {
        private readonly IClientService _clientService;
        public CoreValidationMiddleware(IClientService clientService)
        {
            _clientService = clientService;
        }
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {

            if (context.Request.HttpContext.User.Identity.IsAuthenticated && !context.Request.HttpContext.User.IsInRole("IdentityAdmin_Admin"))
            {
                var origins = context.Request.Headers["Origin"].ToString();
                int clinetId = int.Parse(context.Request.HttpContext.User.FindFirst(s => s.Type == StringConstants.ClaimType.ClientId).Value);
                var allowedCors = await _clientService.GetAllowedOrigins(clinetId);
                if (allowedCors.Count > 0 && !allowedCors.Contains(origins))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return;
                }
            }



            await next(context);
        }
    }
}
