using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Configrations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Identity.Provider.ApplicationServices.Extensions
{
    public static class AddTokenConfiguration
    {
        public static IServiceCollection AddTokenConfigurations(this IServiceCollection Services, X509Certificate2 certificate)
        {
            var ValidIssuer = AppSettings.Configuration.GetSection("JWT:Issuer").Value;

            Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;


            })
                .AddCookie(options =>
                {
                   // options.Cookie.HttpOnly = true;
                })
                .AddJwtBearer(opt =>
                {
                    opt.Authority = ValidIssuer;  // IdentityServer URL (issuer)
                    opt.RequireHttpsMetadata = true;         // Require HTTPS metadata to prevent man-in-the-middle attacks
                    opt.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,
                        ValidIssuer = ValidIssuer,  // Same as above, issuer from your IdentityServer
                        ValidAudience = ValidIssuer,                 // Same as the audience you configured in your Web API
                        IssuerSigningKey = new X509SecurityKey(certificate)
                    };

                });
            return Services;
        }
    }
}
