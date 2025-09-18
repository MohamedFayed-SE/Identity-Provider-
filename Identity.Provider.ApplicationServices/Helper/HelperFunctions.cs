using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.Core.Utility;
using Newtonsoft.Json.Linq;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.Helper
{
    public static class HelperFunctions
    {
        public static ClientIdentifier?  GetIdentifierType(string identifier)
        {
            if (IsValidEmail(identifier))
            {
                return ClientIdentifier.Email;
            }
            else if (IsValidPhoneNumber(identifier))
            {
                return ClientIdentifier.PhoneNumber;
            }
            else if (IsValidUsername(identifier))
            {
                return ClientIdentifier.UserName;
            }
            else
            {
                return null ;
            }
        }
        public static void SetCredentialIdentifier(CredentialDto credential,string identifier)
        {
            if (IsValidEmail(identifier))
            {
                credential.Email = identifier;
            }
            else if (IsValidPhoneNumber(identifier))
            {
                credential.PhoneNumber = identifier;
            }
            else if (IsValidUsername(identifier))
            {
                credential.UserName = identifier;
            }
            else
            {
                return;
            }
        }
        public static bool isValidIdentifier(string identifier)
        {
            if (IsValidEmail(identifier))
            {
                return true;
            }
            else if (IsValidPhoneNumber(identifier))
            {
                return true;
            }
            else if (IsValidUsername(identifier))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static CurrentUserInfo GetCurrentUserInfo(ClaimsPrincipal user)
        {
            var claimDict = user.Claims
         .GroupBy(c => c.Type)
         .ToDictionary(g => g.Key, g => g.Select(c => c.Value).ToList());

            return new CurrentUserInfo
            {
                Name = Get(claimDict, StringConstants.ClaimType.Name),
                CredentialExpiryIn = ParseInt(Get(claimDict, StringConstants.ClaimType.CredentialExpirayIn)),
                UserId = ParseGuid(Get(claimDict, StringConstants.ClaimType.UserId)),
                SessionId = ParseGuid(Get(claimDict, StringConstants.ClaimType.SessionId)),
                ClientIdentifier = ParseInt(Get(claimDict, StringConstants.ClaimType.ClientId)),
                Role = Get(claimDict, StringConstants.ClaimType.Role),
                ClientStatus = Get(claimDict, StringConstants.ClaimType.ClientStatus),
                AllowMultipleSessions = ParseBool(Get(claimDict, StringConstants.ClaimType.AllowMultipleSessions)),
                TempCredential = ParseBool(Get(claimDict, StringConstants.ClaimType.TempCredential)),
                EmailConfirmed = ParseBool(Get(claimDict, StringConstants.ClaimType.EmailConfirmed)),
                PhoneNumberConfirmed = ParseBool(Get(claimDict, StringConstants.ClaimType.PhoneNumberConfirmed)),
                Permission = claimDict.ContainsKey(StringConstants.ClaimType.Permission)
                                ? claimDict[StringConstants.ClaimType.Permission]
                                : ParseJsonList(Get(claimDict, StringConstants.ClaimType.Permission)),
                ManageClients= ParseBool(Get(claimDict, StringConstants.ClaimType.ManageClients)),
                ManageClientsIds = claimDict.TryGetValue(StringConstants.ClaimType.ManageClientsIds, out var values)

                                    ? ParseJsonIntList(values)
                                    : new List<int>()

                    };

           
        }
       

        public static string GenerateDefaultPasssowrd(int? length =null)
        {
            string UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string LowercaseChars = "abcdefghijklmnopqrstuvwxyz";
            string Digits = "0123456789";
            string SpecialChars = "!@#$%^&*()_-+=<>?";
            if (length is null || length < 8) length = 8;

          
            string allCharacters = UppercaseChars + LowercaseChars + Digits + SpecialChars;

           
            var random = new Random();
            var password = new StringBuilder();

            
            password.Append(UppercaseChars[random.Next(UppercaseChars.Length)]);
            password.Append(LowercaseChars[random.Next(LowercaseChars.Length)]);
            password.Append(Digits[random.Next(Digits.Length)]);
            password.Append(SpecialChars[random.Next(SpecialChars.Length)]);

            
            for (int i = password.Length; i < length; i++)
            {
                password.Append(allCharacters[random.Next(allCharacters.Length)]);
            }

            // Shuffle the characters to make the password more random
            var result = new char[password.Length];
            password.ToString().CopyTo(0, result, 0, password.Length);
            random.Shuffle(result);

            return new string(result);


        }
        public static string GenerateDefaultPinCode(int? length = null)
        {
            if (length is null || length < 6) length = 6;

            
            var availableDigits = Enumerable.Range(0, 10).ToList();

            
            var random = new Random();

            
            var pinCode = new System.Text.StringBuilder();

            
            while (pinCode.Length < length)
            {
                // Pick a random digit from available digits
                var digit = availableDigits[random.Next(availableDigits.Count)];

                // Ensure the digit is not already used
                if (!pinCode.ToString().Contains(digit.ToString()))
                {
                    // Add the digit to the PIN code
                    pinCode.Append(digit);

                    // Remove the digit from available digits
                    availableDigits.Remove(digit);
                }
            }

           
            if (IsSequential(pinCode.ToString()))
            {
                // If the generated PIN is sequential, recursively regenerate a valid one
                return GenerateDefaultPinCode(length);
            }

            return pinCode.ToString();
        }
        // Check if the input is a valid email
        public static bool IsValidEmail(string input)
        {
           if(string.IsNullOrWhiteSpace(input))
                return false;
            return Regex.IsMatch(input, StringConstants.RegexEmail);
        }
       

        // Check if the input is a valid phone number (basic validation)
        public static bool IsValidPhoneNumber(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;
            return Regex.IsMatch(input, StringConstants.RegexPhoneNumber);
        }

        // Check if the input is a valid username
        public static bool IsValidUsername(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;
            return Regex.IsMatch(input, StringConstants.RegexUserName);
        }

        #region Private Methods
        private static List<int> ParseJsonIntList(List<string>? values)
        {
            if (values == null || values.Count == 0)
                return new List<int>();

            return values
                .Select(s => int.TryParse(s, out var id) ? id : (int?)null)
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .ToList();
        }
        private static string Get(Dictionary<string, List<string>> dict, string key)
               => dict.ContainsKey(key) ? dict[key].FirstOrDefault() ?? string.Empty : string.Empty;
        private static bool ParseBool(string input)
             => bool.TryParse(input, out var result) && result;
        private static List<string> ParseJsonList(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<string>();
            try
            {
                return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
            catch
            {
                return new List<string>(); // fallback if bad format
            }
        }
        private static int ParseInt(string input)
        {
            return int.TryParse(input, out var result) ? result : 0;
        }
        private static Guid ParseGuid(string input)
        {
            return Guid.TryParse(input, out var result) ? result : Guid.Empty;
        }
        private static bool IsSequential(string pinCode)
        {
            for (int i = 0; i < pinCode.Length - 1; i++)
            {
                int currentDigit = int.Parse(pinCode[i].ToString());
                int nextDigit = int.Parse(pinCode[i + 1].ToString());

                // Check if digits are sequential (e.g., 1-2, 2-3, or 9-8)
                if (Math.Abs(currentDigit - nextDigit) == 1)
                {
                    return true;
                }
            }
            return false;
        }
        #endregion
    }
}
