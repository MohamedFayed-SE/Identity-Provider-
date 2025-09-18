using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.Core.Utility
{
    public static class Enums
    {
       public enum TwoFactorAuthType
        {
            SMS, // Otp Send
            Email, // Enter Otp Registration From Mail,
            PinCode, // Entering Registration PinCode
            Biometric
    
        };
    
     public enum NotificationType
        {
            DeviceBinding,
            Registration,
            ResetCredentila,
            ChnageCredential,
            VerificationOrScope,
            UserLock,
            DefaultCredential,
            Default,

        }
        public enum ClientStatus
        {
            InActive,
            Active,
            Suspended
        }
        public enum Status
        {
            InActive,
            Active,
            PendingDeviceBinding
        }
        public enum UserType
        {
            Employee,
            Customer, // Pernoal 
            Client // Commercial 
        }
        public enum ServiceResponseStatus
        {
            Success,
            ValidationError,
            SavingError,
            UnKnownError,
            NotFound,
            UnAuthrized
        }
        public enum ValidationResponseStatus
        {
            Success,
            InValidUserNameOrPassword,
            ExpiredCredential,
            Lock,
            InActive,
            Suspended,
            RequireTwofactorAuthentication,
            DeviceChanged,
            DeviceInfoRequired,
            ChangeCredentialRequired,
            InValidCredential,
            InValidOTP,
            InValidData,
            UserExist,
            CredentialExist,
            RoleExist,
            ClientExpired,
            NotVerifiedIdentifier


        }
        public enum ClientIdentifier
        {
           PhoneNumber,
           Email,
           EmailAndPhoneNumber,
           UserName,
        }
        public enum CustomGrantType
        {
            Password,
            PinCode,
            Biometric,
        }
        public enum OTBGeneratedFor
        {
            ResetCredential,
            DeviceBinding,
            SelfUnlock,
            Registration,
            ChangePinCode,
            VerifingIdentifier
        }



    }
}
