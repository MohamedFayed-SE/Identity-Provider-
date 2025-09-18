using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.ValidationAttributes;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.ValuObjects
{
    public class ClientConfiguration
    {
        public bool EnablePassword { get; set; }
        [ExclusiveFlagsValidation(nameof(TwoFactorEnabled), ErrorMessage = "Only one of TwoFactorEnabled or EnableDefaultCredential can be enabled.")]

        public bool EnableDefaultCredential { get; set; }
        public bool AllowMultipleSessions { get; set; }
        public int? PasswordComplexityId { get; set; }
        public bool EnablePinCode { get; set; }
        public int? PinCodeComplexityId { get; set; }
        public bool UsePinToLogin { get; set; }
        public int? CredenialExpiredEvery { get; set; } // Number In Monthes
        public int? PolicyId { get; set; }
        public bool AllowSelfUserUnlock { get; set; }
        public bool EnableBiometric { get; set; }
        public int? OTPExpirationInMin { get; set; }
        public int? NumberOfNonRepeatedCredential { get; set; } // number of records that will check on password does not repeated
        public bool EnableDeviceBinding { get; set; }
        [Required]
        [ExclusiveFlagsValidation(nameof(EnableDefaultCredential), ErrorMessage = "Only one of TwoFactorEnabled or EnableDefaultCredential can be enabled.")]
        public bool TwoFactorEnabled { get; set; }

        [ExclusiveFlagsValidation(nameof(EnableDefaultCredential), ErrorMessage = "Only one of AutoSignIn or EnableDefaultCredential can be enabled.")]
        public bool AutoSignIn { get; set; }
        [EnumValueValidation(typeof(ClientIdentifier), ErrorMessage = "Invalid Identifer")]
        public ClientIdentifier Identifier { get; set; }

        public bool VerifyIdentifers { get; set; }



    }
}
