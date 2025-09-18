using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.ValidationAttributes;
using Identity.Provider.Core.Utility;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.AdminClients
{
    public class AdminClientDto:ClientStatusDto
    {
        public int ClientId { get; set; }
        [EnumValueValidation(typeof(ClientIdentifier), ErrorMessage = "Invalid Identifier")]
        public ClientIdentifier ClientIdentifier { get; set; }
        public string? ClientName { get; set; } 
    }
}
