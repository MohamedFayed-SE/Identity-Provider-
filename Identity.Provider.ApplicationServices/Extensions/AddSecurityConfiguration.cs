using AspNetCoreRateLimit;


using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.ApplicationServices.Customizations;
using Identity.Provider.ApplicationServices.Extensions;
using Identity.Provider.ApplicationServices.Services.IdentityServices;
using Identity.Provider.Core.Contexts;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.HostFiltering;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Identity.Provider.Extensions
{
    public static class AddSecurityConfiguration
    {
        public static IServiceCollection AddSecurityConfigurations(this IServiceCollection Services , IConfiguration Configuration)
        {

            string connectionString = Configuration.GetConnectionString("Default");
            
            Services.Configure<JWTSettings>(Configuration.GetSection("JWT"));
            var certSetting = AppSettings.GetSection<DockerSetting>("DockerSetting");
            var certificate = new X509Certificate2(certSetting.CertificatePath, certSetting.CertificatePassword);
            Services.AddInMemoryRateLimiting();

            Services.Configure<IpRateLimitOptions>(options =>
            {
                options.GeneralRules = new List<RateLimitRule>
                {
                    new RateLimitRule
                    {
                        Endpoint = "*",
                        Limit = 30,
                        Period = "1m",
                        PeriodTimespan = TimeSpan.FromSeconds(60)
                    }
                };
            });
            
            Services.AddCors(options =>
            {
                var allowedOrigins = Configuration.GetSection("AllowedCorsOrigin").Get<string[]>();

                options.AddPolicy("AllowAngularDevClient",
                    policy =>
                    {
                        policy.WithOrigins(allowedOrigins)
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });

            Services.Configure<HostFilteringOptions>(options =>
            {
                var allowedHosts = Configuration.GetSection("AllowedHosts").Get<string[]>();
                options.AllowedHosts = allowedHosts; 
            });

            Services.AddIdentity<User, Role>(options =>
            {
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15); 
                options.Lockout.MaxFailedAccessAttempts = 5;  
                options.Lockout.AllowedForNewUsers = true; 
            })
            .AddEntityFrameworkStores<IdentityValuDbContext>() // Use your own DbContext
                .AddDefaultTokenProviders();

            Services.AddIdentityServerConfigurations(certificate)
                .AddTokenConfigurations(certificate)
                .AddPolicyConfigurations();
               

            Services.Configure<IdentityOptions>(opt =>
            {

                opt.User.AllowedUserNameCharacters = string.Empty; // Disallow restriction on UserName

                opt.Password.RequireDigit = false;
                opt.Password.RequireLowercase = false;
                opt.Password.RequireUppercase = false;
                opt.Password.RequireNonAlphanumeric = false;
                opt.Password.RequiredLength = 1; // No length restriction
                opt.Password.RequiredUniqueChars = 0; // No unique characters restriction

            });
            
            return Services;
        }

       



    }
}