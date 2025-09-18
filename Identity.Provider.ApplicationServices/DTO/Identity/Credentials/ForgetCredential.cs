using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Entities.ValuObjects;

namespace Identity.Provider.ApplicationServices.DTO.Identity.Credentials
{
    public class ForgetCredential:DeviceInfo
    {
        [Required]
        [Range(1,int.MaxValue,ErrorMessage ="Invalid Client")]
        public int ClientId { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        [
        RegularExpression("^(?:0)(1[0-9]{2}|2[0-9]{1}|3[0-9]{1}|4[0-9]{1}|5[0-9]{1}|6[0-9]{1}|7[0-9]{1}|8[0-9]{1}|9[0-9]{1})[0-9]{7}$", ErrorMessage = "Invalid Phone Format")]
        public string? PhoneNumber { get; set; }
        public string? UserName { get; set; }
        public bool IsPhone { get; set; }
        
        public CredentialDto ToCredentialDto()
        {
            return new CredentialDto()
            {
                ClientId = ClientId,
                Email = Email,
                PhoneNumber = PhoneNumber,
                UserName = UserName,
                DeviceId = DeviceId,
                OperatingSystem = OperatingSystem,
                Location = Location,

            };
        }
    }
}
