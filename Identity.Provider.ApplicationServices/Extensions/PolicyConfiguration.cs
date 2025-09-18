using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Identity.Provider.ApplicationServices.Extensions
{
    public static class PolicyConfiguration
    {
        public static IServiceCollection AddPolicyConfigurations(this IServiceCollection Services)
        {
            Services.AddAuthorization(options =>
            {
                options.ChangeCredentialPolicy();
            });
            return Services;
        }


        public static AuthorizationOptions ChangeCredentialPolicy(this AuthorizationOptions options)
        {
            options.AddPolicy(StringConstants.Policy.ChangePinCode, polciy =>
            {
                polciy.RequireClaim(StringConstants.ClaimType.Permission, "ChangePinCode");
            });
            options.AddPolicy(StringConstants.Policy.ChangeCredentials, polciy =>
            {
                polciy.RequireClaim(StringConstants.ClaimType.Permission, "ChangeCredentials");
            });
            options.AddPolicy(StringConstants.Policy.SetBioMteric, polciy =>
            {
                polciy.RequireClaim(StringConstants.ClaimType.Permission, "SetBioMteric");
            });
            options.AddPolicy(StringConstants.Policy.EnableDefaultCredential, polciy =>
            {
                polciy.RequireClaim(StringConstants.ClaimType.Permission, StringConstants.ClaimType.EnableDefaultCredential);
            });
            options.AddPolicy(StringConstants.Policy.Authrized, polciy =>
            {
                polciy.RequireClaim(StringConstants.ClaimType.TempCredential, "False");
                polciy.RequireClaim(StringConstants.ClaimType.ClientStatus, "Active");

            });
            return options;
        }
    }

    


}
