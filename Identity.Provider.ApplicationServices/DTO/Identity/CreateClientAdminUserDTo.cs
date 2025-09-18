using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.ValidationAttributes;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class CreateClientAdminUserDTo
    {
        [RequiredIf("isPhone", false, ErrorMessage = "Email Is Required")]
        [EmailAddress]
        public string? Email { get; set; }
        [RequiredIf("isPhone", true, ErrorMessage = "Phone Number Is Required")]
        [RegularExpression("^01[0125][0-9]{8}$", ErrorMessage = "Invalid Phone Number")]
        public string? PhoneNumber { get; set; }
        public string? UserName { get; set; }
        public bool isPhone { get; set; }
        [Required]
        public int ClientId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
