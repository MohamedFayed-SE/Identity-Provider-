using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;

namespace Identity.Provider.ApplicationServices.DTO.Identity
{
    public class FailedCreateUserDto:IdentifierDto
    {
      
        public FailedCreateUserDto(CreateUserDto createUserDto,List<string> errors)
        {
            Email = createUserDto.Email;
            PhoneNumber = createUserDto.PhoneNumber;
            ClientId = createUserDto.ClientId;
            isPhone = createUserDto.isPhone;
            Errors = errors;
        }
        public FailedCreateUserDto(CreateUserDto createUserDto, string message)
        {
            Email = createUserDto.Email;
            PhoneNumber = createUserDto.PhoneNumber;
            ClientId = createUserDto.ClientId;
            isPhone = createUserDto.isPhone;
            Message = message;
        }
        public FailedCreateUserDto(CreateUserDto createUserDto, string message,List<string> errors)
             : this(createUserDto, errors)
        {
            Message = message;
        }
        public List<string> Errors { get; set; }
        public string Message { get; set; }
    }
}
