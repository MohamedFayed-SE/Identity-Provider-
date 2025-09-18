using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.ValidationAttributes;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class GeneratedOTPDto: IdentifierDto
    {
       
        [EnumValueValidation(typeof(OTBGeneratedFor), ErrorMessage = "Invalid Reason.")]
        public OTBGeneratedFor GeneratedFor { get; set; }
    }
}
