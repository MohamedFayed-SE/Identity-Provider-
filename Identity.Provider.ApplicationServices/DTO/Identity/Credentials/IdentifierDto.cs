using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.ValidationAttributes;

namespace Identity.Provider.ApplicationServices.DTO.Identity.Credentials
{
    public class IdentifierDto
    {
        [RequiredIf("isPhone", false, ErrorMessage = "Email Is Required")]
        [EmailAddress]
        public string? Email { get; set; }
        [RequiredIf("isPhone",true,ErrorMessage ="Phone Number Is Required")]
        [RegularExpression("^01[0125][0-9]{8}$", ErrorMessage = "Invalid Phone Number")]
        public string? PhoneNumber { get; set; }
        public string? UserName { get; set; }
        [Required]
        [Range(1,int.MaxValue,ErrorMessage ="Invalid Client")]
        public int ClientId { get; set; }
        public bool  isPhone { get; set; }

        public IdentifierDto(string email,string phoneNumber)
        {
            Email = email;
            PhoneNumber = phoneNumber;
        }
        public IdentifierDto(string email)
        {
            Email = email;
        }
        public IdentifierDto(string email, string phoneNumber,string username)
        {
            Email = email;
            PhoneNumber = phoneNumber;
            UserName = username;
        }
        public IdentifierDto(string email, string phoneNumber, string username,int clientId)
        {
            Email = email;
            PhoneNumber = phoneNumber;
            UserName = username;
            ClientId = clientId;
        }

        public IdentifierDto()
        {
            
        }
    }
}
