using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.ValidationAttributes;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class TwoFactorDto
    {
        public bool TwoFactorEnabled { get; set; }
        [RequiredIf("TwoFactorEnabled", true, ErrorMessage = "twoFactorAuthType Required If TwoFactorEnabled")]
        [EnumValueValidation(typeof(TwoFactorAuthType), ErrorMessage = "Invalid Identifier.")]
        public TwoFactorAuthType? twoFactorAuthType { get; set; }


    }
}
