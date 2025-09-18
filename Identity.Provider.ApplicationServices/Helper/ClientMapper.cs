using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Configrations.Models;

using Identity.Provider.ApplicationServices.Configrations;



//

//
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Utility;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using static System.Net.WebRequestMethods;
using static Identity.Provider.Core.Utility.Enums;
using static Identity.Provider.Core.Utility.StringConstants;


namespace Identity.Provider.ApplicationServices.Helper
{
    public static class ClientMapper
    {
        public static Client ToEntity(this ClientDto model)
        {
            return new Client
            {
                Id=model.Id,
                ClientId=model.ClientId,
                ClientName = model.ClientName,
                Description = model.Description,
                ExpireAt = string.IsNullOrWhiteSpace(model?.ExpireAt) ? null : DateTime.Parse(model.ExpireAt),
                OTPExpirationInMin=model.ClientConfiguration.OTPExpirationInMin,
                AllowedGrantTypes = GetAllowedGrantTypes(model),
                EnableBiometric=model.ClientConfiguration.EnableBiometric,
                EnableDefaultCredential=model.ClientConfiguration.EnableDefaultCredential,
                EnablePassword=model.ClientConfiguration.EnablePassword,
                PasswordComplexityId=model.ClientConfiguration.PasswordComplexityId,
                EnablePinCode=model.ClientConfiguration.EnablePinCode,
                PinCodeComplexityId=model.ClientConfiguration.PinCodeComplexityId,
                UsePinToLogin=model.ClientConfiguration.UsePinToLogin,
                TwoFactorEnabled=model.ClientConfiguration.TwoFactorEnabled,
                VerifyIdentifers=model.ClientConfiguration.VerifyIdentifers,
               AutoSignIn=model.ClientConfiguration.AutoSignIn,
                Identifier=model.ClientConfiguration.Identifier, 
                PolicyId=model.ClientConfiguration.PolicyId,
                NumberOfNonRepeatedCredential=model.ClientConfiguration.NumberOfNonRepeatedCredential,  
                CredenialExpiredEvery=model.ClientConfiguration.CredenialExpiredEvery,
                AllowMultipleSessions=model.ClientConfiguration.AllowMultipleSessions,
                AllowSelfUserUnlock=model.ClientConfiguration.AllowSelfUserUnlock,
                ClientUri=model.ClientUrl??"",
                AllowOfflineAccess = model.AllowOfflineAccess,
                ClientScopes = model.AllowedScopes?.Select(s => new ClientScope
                {
                    ClientId=model.Id,
                    Scope = s
                }).ToList() ?? new List<ClientScope>(),
                IdentityTokenLifetime = 300,
                AccessTokenLifetime = model.AccessTokenLifetime,
                
                RefreshTokenExpiration = model.AbsoluteRefreshTokenLifetime,
                Status=model.Status,
                Claims = model.Claims?.Select(c => new ClientClaim
                {
                    Type = ClaimType.Permission,
                    Value = c,
                    ClientId=model.Id,

                }).ToList() ?? new List<ClientClaim>(),

                AllowedCorsOrigins = model.AllowedCorsOrigins?.Select(o => new ClientCorsOrigin
                {
                    ClientId=model.Id,
                    Origin = o

                }).ToList() ?? new List<ClientCorsOrigin>(),
               EnableDeviceBinding=model.ClientConfiguration.EnableDeviceBinding,
               
            };
        }

        public static ClientDto ToClientDto(this Client model)
        {
            return new ClientDto
            {
                Id = model.Id,

                ClientId = model.ClientId,
                ExpireAt = model.ExpireAt?.Date.ToString("MM/dd/yyyy"),
                ClientUrl=model.ClientUri,
                Status = model.Status,
                Claims = model.Claims?.Where(s => s.Type != StringConstants.ClaimType.EncreptedSecret)
                .Select(c =>
                {
                    return c.Value;
                }).ToList() ?? null,
                ClientName = model.ClientName,
                Description = model.Description,
                ClientConfiguration = GetClientConfigurations(model),
                AllowOfflineAccess = model.AllowOfflineAccess,
                AllowedScopes = model.ClientScopes?.Select(s => s.Scope).ToList(),
                AccessTokenLifetime = model.AccessTokenLifetime,
                AbsoluteRefreshTokenLifetime = model.RefreshTokenExpiration,
                AllowedCorsOrigins = model.AllowedCorsOrigins?.Select(s => s.Origin).ToList(),
                
            };
            }
       
        public static bool TwoFactorEnabled(this Client model)
        {
            return model.TwoFactorEnabled;
        }
        public static bool DefaultCredentialEnabled(this Client model)
        {
            return model.EnableDefaultCredential;
        }
        /// <summary>
        /// get number of minutes 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static int GetTwoFactorExpireInMinutes(this Client model)
        {
            if (model.OTPExpirationInMin is null || model.OTPExpirationInMin.Value == 0)
                return  AppSettings.GetSection<IdentityServerSettings>
                (StringConstants.AppSettingsKeys.IdentityServerSettings).OTPDurantionInMinuts;
            else
                return model.OTPExpirationInMin.Value;
        }
        public static bool AllowMultiSessions(this Client model)
        {
            return model.AllowMultipleSessions;
        }
        public static bool PasswordEnabled(this Client model)
        {
           return model.AllowedGrantTypes.FirstOrDefault(s => s.GrantType == CustomGrantTypes.Password) !=null?true: false;
        }
        public static bool DeviceBindingEnabled(this Client model)
        {
            return model.EnableDeviceBinding; 
        }
        public static bool PinCodeEnabled(this Client model)
        {
            return (model.EnablePinCode);
        }
        public static bool AllowSelfUserUnlock(this Client model)
        {
            return model.AllowSelfUserUnlock;
        }
        
        public static bool UsePinToLogin(this Client model)
        {
            return model.AllowedGrantTypes.FirstOrDefault(s => s.GrantType == CustomGrantTypes.PinCode) != null ? true : false;
        }
        public static bool BiometricEnabled(this Client model)
        {
            return model.AllowedGrantTypes.FirstOrDefault(s => s.GrantType == StringConstants.CustomGrantTypes.Biometric) != null ? true : false;
        }
        public static bool IsExpired(this Client model)
        {
            if(model.ExpireAt !=null && DateTime.Now.Date >= model.ExpireAt.Value.Date)
                return true;
            else
                return false;
        }
        public static ClientIdentifier GetClientIdentifierType(this Client model)
        {
            return model.Identifier;

        }
        public static string GetSuffixClientIdentifier(this Client model,string identifierValue)
        {
            return model.ClientId + "_" + identifierValue;

        }
       
       

        public static DateTime? GetPasswordExpiryDate(this Client client)
        {
               
                return client.CredenialExpiredEvery > 0 ? DateTime.Now.AddDays((double)client.CredenialExpiredEvery) : null;
            
        }
        
        public static bool IsLockedEnabled(this Client client)
        {
           return client.PolicyId>0?true:false;
        }

       
        private static List<ClientGrantType> GetAllowedGrantTypes(ClientDto model)
        {
            var clientGrantTypes = new List<ClientGrantType>();
            if (model.ClientConfiguration.EnablePassword)
                clientGrantTypes.Add(new ClientGrantType()
                {
                    GrantType = StringConstants.CustomGrantTypes.Password,
                    ClientId=model.Id
                });
            if (model.ClientConfiguration.EnablePinCode && model.ClientConfiguration.UsePinToLogin)
                clientGrantTypes.Add(new ClientGrantType()
                {
                    GrantType = StringConstants.CustomGrantTypes.PinCode,
                    ClientId = model.Id
                });
            if (model.ClientConfiguration.EnableBiometric)
                clientGrantTypes.Add(new ClientGrantType()
                {
                    ClientId=model.Id,
                    GrantType = StringConstants.CustomGrantTypes.Biometric,

                });
            



            return clientGrantTypes;


        }

        public static ClientConfigurationDto GetClientConfigurations(this Client client)
        {
            var result = new ClientConfigurationDto();
            result.EnableDefaultCredential=client.EnableDefaultCredential;
            result.EnablePassword=client.EnablePassword;
            result.EnablePinCode=client.EnablePinCode;
            result.PinCodeComplexityId=client.PinCodeComplexityId;
            result.PasswordComplexityId = client.PasswordComplexityId;
            result.AllowMultipleSessions=client.AllowMultipleSessions;
            result.AllowSelfUserUnlock=client.AllowSelfUserUnlock;
            result.EnableBiometric=client.EnableBiometric;
            result.EnableDeviceBinding=client.EnableDeviceBinding;
            result.Identifier= client.Identifier;
            result.PolicyId=client.PolicyId;
            result.TwoFactorEnabled=client.TwoFactorEnabled;
            result.NumberOfNonRepeatedCredential=client.NumberOfNonRepeatedCredential;
            result.CredenialExpiredEvery=client.CredenialExpiredEvery;
            result.UsePinToLogin=client.UsePinToLogin;
            result.AutoSignIn=client.AutoSignIn; 
            result.VerifyIdentifers=client.VerifyIdentifers;
            result.OTPExpirationInMin=client.OTPExpirationInMin;
        

           

            return result;
        }



        
        

        }

     
    


    }

