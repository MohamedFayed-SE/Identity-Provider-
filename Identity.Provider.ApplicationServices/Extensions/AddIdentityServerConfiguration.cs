using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Services.IdentityServices;
using Identity.Provider.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Identity.Provider.Core.Contexts;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;

namespace Identity.Provider.ApplicationServices.Extensions
{
    public static class AddIdentityServerConfiguration
    {
        public static IServiceCollection AddIdentityServerConfigurations(this IServiceCollection Services, X509Certificate2 certificate)
        {
            string connectionString = AppSettings.Configuration.GetConnectionString("Default");

            //Services.AddIdentity<User, Role>()
            // .AddEntityFrameworkStores<IdentityValuDbContext>()
            // .AddDefaultTokenProviders();


            return Services;
        }
    }
}
