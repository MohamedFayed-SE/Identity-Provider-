using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Utility;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;

namespace Identity.Provider.ApplicationServices.Helper
{
    public  class JwtHandler
    {
        
           private readonly JWTSettings _jwtSettings;

            public JwtHandler(IOptions<JWTSettings> options)
            {
                _jwtSettings = options.Value;
            }
            private SigningCredentials GetSigningCredentials()
            {
                var certSetting = AppSettings.GetSection<DockerSetting>("DockerSetting");

                var certificate = new X509Certificate2(certSetting.CertificatePath, certSetting.CertificatePassword);
                 var rsaKey = certificate.GetRSAPrivateKey();
                var signingKey = new RsaSecurityKey(rsaKey);

            return new SigningCredentials(signingKey, SecurityAlgorithms.RsaSha256);

            //var key = Encoding.UTF8.GetBytes(_jwtSettings.Key);
            //var secret = new SymmetricSecurityKey(key);
            //return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
        }
        public List<Claim> GetClaims(User user, List<string> permissions,string? roleName=null,List<string>? ManageClientsIds=null)
            {
           
                    try
                    {
                            var claims = GetDefaultClaims(user,roleName);


                                    permissions.ForEach(x =>
                                    {
                                        claims.Add(new Claim(StringConstants.ClaimType.Permission, x));
                                        
                                     });

                            if (ManageClientsIds != null && ManageClientsIds.Count > 0)
                            {
                                ManageClientsIds.ForEach(p =>
                                {
                                    claims.Add(new Claim(StringConstants.ClaimType.ManageClientsIds, p));
                                });
                            }
                               
                       

                        return claims;

                    } catch (Exception ex)
                    {
                        throw ex;
                    }
              
            }
        public List<Claim> GetClaims(User user, List<string> permissions, Role?  role, List<string>? ManageClientsIds = null)
        {

            try
            {
                var claims = GetDefaultClaims(user, role.Name);

                claims.Add(new Claim(StringConstants.ClaimType.ManageClients, role.ManageClients.ToString()));
                permissions.ForEach(x =>
                {
                    claims.Add(new Claim(StringConstants.ClaimType.Permission, x));

                });

                if (ManageClientsIds != null && ManageClientsIds.Count > 0)
                {
                    ManageClientsIds.ForEach(p =>
                    {
                        claims.Add(new Claim(StringConstants.ClaimType.ManageClientsIds, p));
                    });
                }



                return claims;

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        private List<Claim> GetDefaultClaims(User user,string roleName)
        {
            string allowMutileSessions = user.Client == null ? "true" : user.Client.AllowMultiSessions().ToString();
            int credentialExpiaryIn = 0;
            if (user.ExpireAt != null)
            {
                credentialExpiaryIn = (user.ExpireAt.Value.Date - DateTime.Now.Date).Days;
            }
            var claims= new List<Claim>
                                {

                                     new Claim(StringConstants.ClaimType.Name, user.FirstName + "_" +user.LastName),
                                     new Claim(StringConstants.ClaimType.CredentialExpirayIn,credentialExpiaryIn.ToString()),
                                     new Claim(StringConstants.ClaimType.UserId, user.Id),
                                     new Claim(StringConstants.ClaimType.SessionId,Guid.NewGuid().ToString()),
                                    new Claim(StringConstants.ClaimType.ClientId, user.ClientId.ToString()),
                                    new Claim(StringConstants.ClaimType.Role, roleName),
                                    new Claim(StringConstants.ClaimType.ClientStatus, user.Client==null? "Active":user.Client.Status.ToString()),
                                    new Claim(StringConstants.ClaimType.AllowMultipleSessions,allowMutileSessions),
                                    new Claim(StringConstants.ClaimType.TempCredential,user.IsTempCredential is null?"False" :user.IsTempCredential.ToString()),
                                };

            if (user.Client != null && user.Client.EnableDefaultCredential)
                claims.Add(new Claim(StringConstants.ClaimType.Permission, StringConstants.ClaimType.EnableDefaultCredential));

            if (user.Client != null && user.Client.VerifyIdentifers)
            {
                claims.Add(new Claim(StringConstants.ClaimType.EmailConfirmed, user.EmailConfirmed.ToString()));
                claims.Add(new Claim(StringConstants.ClaimType.PhoneNumberConfirmed, user.PhoneNumberConfirmed.ToString()));
            };
            return claims;
        }
        public string GenerateToken(User user, List<string> permistions,string roleName)
        {
            var claims = GetClaims(user, permistions,roleName);
            var signingCredentials = GetSigningCredentials();

            var tokenOptions = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_jwtSettings.ExpiryInMinutes)),
                signingCredentials: signingCredentials);
            return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        }
        public string GenerateScopeToken(List<Claim> claims,int expirationTimeInMinuts)
        {
            var signingCredentials = GetSigningCredentials();
            var expirationTime = expirationTimeInMinuts > 0 ? expirationTimeInMinuts : _jwtSettings.ExpiryInMinutes;
            var tokenOptions = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(expirationTime)),
                signingCredentials: signingCredentials);
            return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        }

        

    }
    
}
