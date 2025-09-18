using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Utility;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class UserDto
    {
        public string Id { get; set; }
        public string? ClientName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set; } 
        public string? LockoutEnd { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string Status { get; set; }
        public string UserType { get; set; }
        public byte PasswordLockedCount { get; set; }
        public byte PinLockedCount { get; set; } // Number of locked from pin
        public byte PinAccessFailedCount { get; set; }
        public int PasswordFailedCount { get; set; }
        public string? ExpireAt { get; set; }
        public string? CreatedAt { get; set; }
       
       
    }
}
