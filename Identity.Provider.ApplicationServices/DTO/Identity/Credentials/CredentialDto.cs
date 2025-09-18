using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.ValidationAttributes;
using Identity.Provider.Core.Entities.ValuObjects;

namespace Identity.Provider.ApplicationServices.DTO.Identity.Credentials
{
    public class CredentialDto:DeviceInfo
    {
        [EmailAddress]
        public string? Email { get; set; }
        
       [RegularExpression("^01[0125][0-9]{8}$",ErrorMessage ="Invalid Phone Number")]
        public string? PhoneNumber { get; set; }
        public string? Password { get; set; }
        public string? UserName { get; set; }
        public string? PinCode { get; set; }
        [RequiredIf("ChannelName","")]
        //[Range(1, int.MaxValue, ErrorMessage = "Client Is Required")]
        public int ClientId { get; set; }
        [RequiredIf("ClientId", 0)]
        public string? ChannelName { get; set; }
        public string? BiometricHashed {  get; set; }

        public CredentialDto(string password,string pinCode)
        {
            Password = password;
            PinCode = pinCode;
        }
        public CredentialDto()
        {
            
        }
        public CredentialDto(int clientId,string email,string userName,string phoneNumber)
        {
            ClientId = clientId;
            Email = email;
            UserName = userName;
            PhoneNumber = phoneNumber;
        }
        public CredentialDto(string channelName, string email, string userName, string phoneNumber)
        {
            ChannelName = channelName;
            Email = email;
            UserName = userName;
            PhoneNumber = phoneNumber;
        }
        
        public CredentialDto(string email,string password,int clientId)
        {
            Email = email;
            Password=password;
            ClientId = clientId;
        }



    }
}
