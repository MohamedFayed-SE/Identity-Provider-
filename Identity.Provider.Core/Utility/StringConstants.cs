using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Identity.Provider.Core.Utility
{
    public static class StringConstants
    {
        #region Regex
       
        public const string RegexUppercase = @"[A-Z]";
        public const string RegexLowercase = @"[a-z]";
        public const string RegexSpecialChar = @"[^a-zA-Z0-9]";
        public const string RegexDigit = @"\d";
        public const string RegexEmail = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
        public const string RegexPhoneNumber = @"^(\+20|0)?(10|11|12|15)[0-9]{8}$";
        public const string RegexUserName = @"^[a-zA-Z0-9_]{3,20}$";
        #endregion


        public static class ClaimType
        {
            public const string Name = "Name";
            public const string Permission = "Permission";
            public const string ManageClients = "ManageClients";
            public const string ManageClientsIds = "ManageClientsIds";
            public const string Email = "Email";
            public const string ClientId = "ClientIdentifier";
            public const string ClientName = "client_id";
            public const string SessionId = "SessionId";
            public const string FirstName = "FirstName";
            public const string EncreptedSecret = "EncreptedSecret";
            public const string AllowMultipleSessions = "AllowMultipleSessions";
            public const string EmailConfirmed = "EmailConfirmed";
            public const string PhoneNumberConfirmed = "PhoneNumberConfirmed";
            public const string ClientStatus = "ClientStatus";
            public const string EnableDefaultCredential = "EnableDefaultCredential";
            public const string Role = ClaimTypes.Role;
            public const string AccessLifeTimeToken = "AccessLifeTimeToken";
            public const string UserId = "UserId";
            public const string ExpirationTime = "exp";
            public const string CredentialExpirayIn = "CredentialExpiryIn";
            public const string TempCredential = "TempCredential";
        }

        public class NotificationMessages
        {
            #region GeneratedFor Texts
            public const string GeneratedForDeviceBinding = "DeviceBinding";
            public const string GeneratedForSelfUnlock = "GeneratedForSelfUnlock";
            public const string GeneratedResetCredential = "GeneratedResetCredential";
            public const string GeneratedForRegistration= "Registration";
            public const string GeneratedForVerifingIdentifier = "VerifingIdentifier";
            #endregion;

            public const string OTPRegistrationMessageAr = "استخدم كود {0} لتسجيل الدخول. انشئ كلمة سر جديدة ولا تفصح عنها لاحد";

            public const string OTPVerficationMessageAr = "استخدم كود {0} للتحقيق.لا تفصح عنها لاحد";
            public const string OTPDeviceVerficationMessageAr = " برجاء العلم انه يتم الدخول لحسابك  من جهاز اخر,برجاء استخدم كود {0} للتحقيق.لا تفصح عنها لاحد";
            public const string DefaultCredentialMessage = "Your Account has been created with default Credential:{0}";
            public const string DefaultCredentialArMessage = "{0} تم انشاء حسابك بنجاح برجاء ادخال كلمه المرور ";

            public static string SetMessageParameter(string message,string value) => string.Format(message, value);


            public static class Providers
            {
                public const string Vodafone = "Vodafone";
                public const string OBIP = "OBIP";
            }


        }
        
        public class NotificationSubjects
        {
            public const string OTP = "OTP";
            public const string DefaultPassword = "Registration Default Password";
        }
        public class QueueNames
        {
            public const string Users = "Users";
            public const string CreatedUser = "CreatedUser";
            public const string FailedUsers = "FailedCreatedUsers";
        }
        public static class CustomGrantTypes
        {
            public const string Implicit = "implicit"; // to return the url with access token by another provider
            public const string ClientCredentials = "client_credentials"; // let user enter the userName and password with client id
            public const string RefreshToken = "refresh_token"; // Allows a client to obtain a new access token using a refresh token that was previously issued.
            public const string DeviceAuthorization = "device_code"; // Allows a client to obtain a new access token using a refresh token that was previously issued.
            public const string HybridFlow = "hybrid";
            public const string Password = "password";
            public const string PinCode = "pin_code";
            public const string Biometric = "biometric";
            public const string BiometricKey = "biometric_valu";

        }
       
        public static class Scopes
        {
            public const string OpenId = "openid";
            public const string Profile = "profile";
            public const string Email = "email";
            public const string Address = "address";
            public const string Phone = "phone";
            // Define other scopes as needed
        }
        public static class ScopesProperties
        {
            public const string TokenExpirationTime = "AccessLifeTimeToken";
            public const string TwoFactorAuthType = "TwoFactorAuthType";
        }

        public static class AppSettingsKeys
        {
            public const string IdentityServerSettings="IdentityServerSettings";
            public const string EmailSettings = "EmailSettings";
            public const string SMSSettings = "SMSSettings";
            public const string RabbitMQSettings = "MQServer";

        }

        public static class ClientConfigurations
        {
            public const string PasswordComplixty = "PasswordComplixty";
            public const string PinComplixty = "PinComplixty";
            public const string TwoFactorEnabled = "TwoFactorEnabled";
            public const string PinCodeEnabled = "PinCodeEnabled";
            public const string CredenialExpiredEvery = "CredenialExpiredEvery";
            public const string Policy = "Policy";
            public const string NumberOfNonRepeatedCredential = "NumberOfNonRepeatedCredential";
            public const string EnableDeviceBinding = "EnableDeviceBinding";
            public const string AllowMultipleSessions = "AllowMultipleSessions";
            public const string AllowSelfUserUnlock = "AllowSelfUserUnlock";
            public const string EnableDefaultCredential = "EnableDefaultCredential";
            public const string TwoFactorAuthType = "TwoFactorAuthType";
            public const string Identifier = "Identifier";
            public const string UsePinToLogin = "UsePinToLogin";

        }
        
       public static class Policy
        {
            public const string ChangePinCode = "ChangePinCode";
            public const string SetBioMteric = "SetBioMteric";
            public const string ChangeCredentials = "ChangeCredentials";
            public const string EnableDefaultCredential = "EnableDefaultCredential";
            public const string Authrized = "Authrized";


        }
        public static class Roles
        {
            public const string SuperAdmin = "IdentityAdmin_Admin";
            public const string DashBaordAdmin = "DashBoardAdmin";
        }


    }
}
