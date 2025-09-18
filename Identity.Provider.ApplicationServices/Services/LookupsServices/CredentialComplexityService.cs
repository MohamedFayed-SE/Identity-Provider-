using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AutoMapper;

using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.ApplicationServices.Interfaces.Lookups;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Entities.ValuObjects;
using Identity.Provider.Core.Interfaces;
using Identity.Provider.Core.Utility;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;

namespace Identity.Provider.ApplicationServices.Services.LookupsServices
{
    public class CredentialComplexityService : BaseService<CredentialComplexity, CredentialComplexity, int>
        , ICredentialComplexityService
    {
        private readonly IGenericRepository<CredentialComplexity, int> _passwordComplixtyRepo;
        private readonly IMapper _mapper;
        public CredentialComplexityService(IGenericRepository<CredentialComplexity, int> passwordRepo
            , IMapper mapper)
           : base(passwordRepo, mapper)
        {
            _passwordComplixtyRepo = passwordRepo;
            _mapper = mapper;
        }
        public  bool IsValidComplixty(CredentialComplexity complexity,string credential)
        {

            if (complexity is null)
                return true;
            else
            {
                if (!string.IsNullOrWhiteSpace(complexity.Regex))
                    return Regex.IsMatch(credential, complexity.Regex);
                else
                    return IsMatchedFlags(credential, complexity);
            }

                
            
        }
        public ResultValidation IsValidCredintial(CredentialDto credintial, Client client)
        {
            bool valid = true;
            var result = new ResultValidation();

            var grantTypes = client.AllowedGrantTypes.Select(s => s.GrantType);

            var passwordValidationResult =  IsValidPasswordComplexity(grantTypes.ToList(), client, credintial.Password);
            result.Errors = passwordValidationResult.Errors;
            var pinValidationResult =  IsValidPinCodeComplexity(grantTypes.ToList(), client, credintial.PinCode);
            result.Errors.AddRange(pinValidationResult.Errors);

            if (client.DeviceBindingEnabled())
            {
                if (!IsValidDeviceData(credintial))
                {
                    valid = false;
                    result.Errors.Add("Device Info Is Required");
                }
            }

            if (!IsValidIdentifier(credintial, client))
            {
                valid = false;
                result.Errors.Add($"{client.GetClientIdentifierType().ToString()} Is Required");
            }


            result.Succeeded = result.Errors.Count > 0 ? false : true;
            return result;


        }
        private  ResultValidation IsValidPasswordComplexity(List<string> clientGrantTypes, Client client, string password)
        {
            var result = new ResultValidation();
            if (clientGrantTypes.Contains(StringConstants.CustomGrantTypes.Password))
            {
                if (string.IsNullOrWhiteSpace(password))
                {
                    result.Succeeded = false;
                    result.Errors.Add("Password Is Required");
                }
                else
                {
                    
                    
                        result.Succeeded =  IsValidComplixty(client.PasswordComplexity, password);
                        if (!result.Succeeded)
                            result.Errors.Add("Invalid Password Format");
                    }
                }

                return result;
            }
            
        private  ResultValidation IsValidPinCodeComplexity(List<string> clientGrantTypes, Client client, string pincode)
        {
            var result = new ResultValidation();
            if (clientGrantTypes.Contains(StringConstants.CustomGrantTypes.PinCode))
            {
                if (string.IsNullOrWhiteSpace(pincode))
                {
                    result.Succeeded = false;
                    result.Errors.Add("PinCode Is Required");
                }
                else
                {
                 
                    
                        result.Succeeded = IsValidComplixty(client.PinCodeComplexity, pincode);
                        if (!result.Succeeded)
                            result.Errors.Add("Invalid Pin Format");
                    
                }
                return result;
            }
            else
            {
                result.Succeeded = true;
                return result;
            }




        }

        private bool IsMatchedFlags(string credintial, CredentialComplexity complexity)
        {
            var valid = true;
            if (credintial.Length < complexity.MinLength)
                valid = false;

            if (valid && complexity.RequireDigits)
                valid = Regex.IsMatch(credintial, StringConstants.RegexDigit);

            if (valid && complexity.RequireLowerCase)
                valid = Regex.IsMatch(credintial, StringConstants.RegexLowercase);

            if (valid && complexity.RequireUpperCase)
                valid = Regex.IsMatch(credintial, StringConstants.RegexUppercase);

            if (valid && complexity.RequireSpechialCharcter)
                valid = Regex.IsMatch(credintial, StringConstants.RegexSpecialChar);
            return valid;
        }

        private bool IsValidDeviceData(DeviceInfo device)
        {
            if (string.IsNullOrWhiteSpace(device.DeviceId) || string.IsNullOrWhiteSpace(device.OperatingSystem))
                return false;
            else
                return true;
        }
        private bool IsValidIdentifier(CredentialDto credential, Client client)
        {
            var clientIdentitfier = client.GetClientIdentifierType();
            bool isvalid;
            switch (clientIdentitfier)
            {
                case Enums.ClientIdentifier.Email:
                    isvalid = HelperFunctions.IsValidEmail(credential.Email);
                    break;

                case Enums.ClientIdentifier.UserName:
                    isvalid = HelperFunctions.IsValidUsername(credential.UserName);
                    break;

                case Enums.ClientIdentifier.PhoneNumber:
                    isvalid = HelperFunctions.IsValidPhoneNumber(credential.PhoneNumber);
                    break;

                case Enums.ClientIdentifier.EmailAndPhoneNumber:

                    if (!HelperFunctions.IsValidEmail(credential.Email) || !HelperFunctions.IsValidPhoneNumber(credential.PhoneNumber))
                        isvalid = false;
                    else
                        isvalid = true;
                    break;

                default:
                    isvalid = false;
                    break;
            }
            return isvalid;
        }
    }
}
