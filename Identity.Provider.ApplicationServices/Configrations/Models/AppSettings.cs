using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.Core.Utility;
using Microsoft.Extensions.Configuration;

namespace Identity.Provider.ApplicationServices.Configrations
{
    public static class AppSettings
    {
        public static IConfiguration Configuration;

        private static string encryptionExtension = null;

        private static List<string> allowedCorsOrigin = null;
        private static int numberofNotVerifiedOTP = 0;
        private static SMSSettings  smsSettings;
        public static SMSSettings SMSSettings
        {
            get
            {
                if (smsSettings == null)
                    smsSettings = GetSection<SMSSettings>(StringConstants.AppSettingsKeys.SMSSettings);
                return smsSettings;
            }
        }
        public static List<string> AllowedCorsOrigin
        {
            get
            {
                if (allowedCorsOrigin == null)
                    allowedCorsOrigin = GetSection<List<string>>("AllowedCorsOrigin");
                return allowedCorsOrigin;
            }
        }
        public static int NumberofNotVerifiedOTP
        {
            get
            {
                if (numberofNotVerifiedOTP == 0)
                    numberofNotVerifiedOTP = GetSection<IdentityServerSettings>(StringConstants.AppSettingsKeys.IdentityServerSettings).NumberOfNotVerifiedOTP;
                return numberofNotVerifiedOTP;
            }
        }

        private static VodafoneProvider? vodafoneProviderSetting = null;
        public static VodafoneProvider VodafoneProviderSetting
        {
            get
            {
                if (vodafoneProviderSetting == null)
                    vodafoneProviderSetting = GetSection<SMSSettings>(StringConstants.AppSettingsKeys.SMSSettings).VodafoneProvider;
                return vodafoneProviderSetting;
            }
        }
        
        public static T GetSection<T>(string key)
        {
            return Configuration.GetSection(key).Get<T>();
        }
       
    }
}
