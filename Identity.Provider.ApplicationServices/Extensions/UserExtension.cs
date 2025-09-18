using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.Core.Entities;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.Extensions
{
    public static class UserExtension
    {
        public static string GetIdentifier(this User user, bool? isPhone=false)
        {
            string identifier = string.Empty;
            switch (user.Client.GetClientIdentifierType())
            {
                case ClientIdentifier.Email:
                    identifier =user.Email;
                    break;

                case ClientIdentifier.PhoneNumber:
                    identifier = user.PhoneNumber;
                    break;
                case ClientIdentifier.EmailAndPhoneNumber:
                    if (isPhone.Value)
                        identifier=user.PhoneNumber;
                    else
                        identifier = user.Email;
                    break;

            }
            return identifier;

        }

        public static void SetBioMetric(this User user, string biometric)
        {
            var combinedValue = Converter.Hasher.HashData(user.DeviceId + biometric);
            user.BiometricKey = combinedValue;
            // return user.BiometricKey;
        }
       
    }
}
