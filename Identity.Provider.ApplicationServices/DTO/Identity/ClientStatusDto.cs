using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.ValidationAttributes;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class ClientStatusDto
    {
        public DateTime? ExpireAt { get; set; }
        [EnumValueValidation(typeof(ClientStatus), ErrorMessage = "Invalid Client Status.")]
        public ClientStatus? Status { get; set; }
    }
}
