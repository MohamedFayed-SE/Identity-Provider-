using System.Security.Cryptography;
using AspNetCoreRateLimit;




using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Customizations;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Exceptions;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.Interfaces.AdminClient;
using Identity.Provider.ApplicationServices.Interfaces.Identity;
using Identity.Provider.ApplicationServices.Interfaces.Lookups;
using Identity.Provider.ApplicationServices.Interfaces.Notifications;
using Identity.Provider.ApplicationServices.Services;
using Identity.Provider.ApplicationServices.Services.AdminClientServices;
using Identity.Provider.ApplicationServices.Services.BackGroundServices;
using Identity.Provider.ApplicationServices.Services.IdentityServices;
using Identity.Provider.ApplicationServices.Services.LookupsServices;
using Identity.Provider.ApplicationServices.Services.NotificationServices;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Interfaces;
using Identity.Provider.Core.Repositories;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Provider.Extensions
{
    public static class AddRegistredService
    {
        public static IServiceCollection AddRegistredServices(this IServiceCollection Services) 
        {
            Services.AddHttpContextAccessor();
            Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            Services.AddHostedService<UserQueueBackgroundService>();
            Services.AddMemoryCache();
            Services.AddScoped<JwtHandler>();
            Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
            Services.AddScoped<IScopeServices,ScopeService>();
            Services.AddScoped<IClientService, ClientService>();
            Services.AddScoped<ICredentialComplexityService, CredentialComplexityService>();
            Services.AddScoped<IUserOTPService, UserOTPService>();
            Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
            Services.AddScoped<IRoleServices, RoleServices>();
            Services.AddScoped<IActionService,ActionService>();
            Services.AddScoped<INotificationService, NotificationService>();
            Services.AddScoped<IUserCredentialService, UserCredentialService>();
            Services.AddScoped<IUserService, UserService>();
            Services.AddScoped<IQueueService, QueueService>();
            Services.AddScoped<IPolicyService, PolicyService>();
            Services.AddScoped<IClientAdminService, ClientAdminService>();
            Services.AddTransient<IExternalProviderServices, ExternalProviderServices>();
            Services.AddScoped<SignInManagerCustomization>();
            Services.AddScoped<RoleManagerCustomization>();
            Services.AddScoped<UserManagerCustomization>();
            Services.AddHttpClient();
           

            Services.AddScoped<IAuthService, AuthService>();
            Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = actionContext =>
                {
                    var errors = actionContext.ModelState
                        .Where(e => e.Value.Errors.Count > 0)
                        .SelectMany(x => x.Value.Errors)
                        .Select(x => x.ErrorMessage).ToList();

                    var errorResponse = new ValidationErrorServiceResponse<string>(errors);
                    

                    return new BadRequestObjectResult(errorResponse);
                };
            });
            return Services;
        }
    }
}
