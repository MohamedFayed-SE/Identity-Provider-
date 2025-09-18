using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.Core.Utility;

namespace Identity.Provider.ApplicationServices.Helper
{
    public static class Converter
    {
        public class Hasher
        {
            private const int IterationCount = 10000;
            private const int SaltLength = 16; // Length of salt in bytes
            private const int HashLength = 32; // Length of the hash (SHA-256 is 32 bytes)

            // Hash the input using PBKDF2 (HMACSHA256)
            public static string HashData(string planText)
            {
                if(string.IsNullOrWhiteSpace(planText))
                    return null;
                // Generate a random salt using RandomNumberGenerator
                byte[] salt = new byte[SaltLength];
                using (var rng = RandomNumberGenerator.Create())  // Use the modern RandomNumberGenerator class
                {
                    rng.GetBytes(salt);
                }

                // Use PBKDF2 with HMACSHA256
                using (var pbkdf2 = new Rfc2898DeriveBytes(planText, salt, IterationCount, HashAlgorithmName.SHA256))
                {
                    byte[] hash = pbkdf2.GetBytes(HashLength);

                    // Combine the salt and hash to return the result
                    byte[] hashBytes = new byte[SaltLength + HashLength];
                    Array.Copy(salt, 0, hashBytes, 0, SaltLength);
                    Array.Copy(hash, 0, hashBytes, SaltLength, HashLength);

                    // Convert the result to a Base64 string
                    return Convert.ToBase64String(hashBytes);
                }
            }

            // Verify the hash by comparing the stored hash with the input password
            public static bool VerifyHashing(string storedHash, string planText)
            {
                if (string.IsNullOrEmpty(planText) || string.IsNullOrWhiteSpace(storedHash))
                    return false;

                byte[] hashBytes = Convert.FromBase64String(storedHash);

                // Extract the salt from the stored hash
                byte[] salt = new byte[SaltLength];
                Array.Copy(hashBytes, 0, salt, 0, SaltLength);

                // Extract the hash from the stored hash
                byte[] expectedHash = new byte[HashLength];
                Array.Copy(hashBytes, SaltLength, expectedHash, 0, HashLength);

                // Use PBKDF2 to hash the input password with the stored salt
                using (var pbkdf2 = new Rfc2898DeriveBytes(planText, salt, IterationCount, HashAlgorithmName.SHA256))
                {
                    byte[] computedHash = pbkdf2.GetBytes(HashLength);

                    // Compare the computed hash with the stored hash
                    for (int i = 0; i < HashLength; i++)
                    {
                        if (computedHash[i] != expectedHash[i])
                        {
                            return false;
                        }
                    }
                }

                return true;
            }
        }
      //  public static string GetSch256String(string value) => value.Sha256();
        public static string GetSecureHash(string phoneNumber,string senderName,string message)
        {
            string secureHash = string.Empty;

            StringBuilder msgBuilder = new StringBuilder();
            msgBuilder.Append(string.Format("AccountId={0}&Password={1}", AppSettings.VodafoneProviderSetting.AccountID, AppSettings.VodafoneProviderSetting.Password));
            
            msgBuilder.Append(string.Format("&SenderName={0}&ReceiverMSISDN={1}&SMSText={2}", senderName, phoneNumber,message?.TrimEnd()));
            
            System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
            byte[] keyByte = encoding.GetBytes(AppSettings.VodafoneProviderSetting.SecretKey);
            HMACSHA256 hmacsha256 = new HMACSHA256(keyByte);

            byte[] messageBytes = encoding.GetBytes(msgBuilder.ToString());
            byte[] hashmessage = hmacsha256.ComputeHash(messageBytes);
            secureHash = ByteToString(hashmessage);

            return secureHash;
        }
        public static string ByteToString(byte[] buff)
        {
            string sbinary = "";

            for (int i = 0; i < buff.Length; i++)
            {
                sbinary += buff[i].ToString("X2"); // hex format
            }
            return (sbinary);
        }

        public static string Encrypt(string plainText, string? key = null, string? iv = null)
        {
            if (string.IsNullOrWhiteSpace(plainText))
                return null;

            byte[] keyBytes= new byte[32];
            byte[] ivBytes=new byte[16];
            if(string.IsNullOrWhiteSpace(key) && string.IsNullOrWhiteSpace(iv))
            {
                var identitySettings = AppSettings.GetSection<IdentityServerSettings>(StringConstants.AppSettingsKeys.IdentityServerSettings);
                keyBytes = Encoding.UTF8.GetBytes(identitySettings.EncryptionKey);
                 ivBytes = Encoding.UTF8.GetBytes(identitySettings.EncryptionSalt);
            }
            else
            {
                 keyBytes = Encoding.UTF8.GetBytes(key);
                 ivBytes = Encoding.UTF8.GetBytes(iv); // AES block size is 16 bytes for IV, can use zero or random IV
            }



            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = keyBytes;
                aesAlg.IV = ivBytes; // Initialize with a fixed IV for simplicity, you could also generate a random IV here

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    using (StreamWriter sw = new StreamWriter(cs))
                    {
                        sw.Write(plainText); // Write the plaintext to the CryptoStream
                    }

                    // Return the encrypted text as a Base64 string
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        
        public static string Decrypt(string cipherText, string key,string iv)
        {
            // Convert the key to a byte array (ensure it's the correct size for AES)
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] ivBytes = Encoding.UTF8.GetBytes(iv); // AES block size is 16 bytes for IV, same as used during encryption

            // Convert the Base64-encoded cipherText to a byte array
            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = keyBytes;
                aesAlg.IV = ivBytes; // Initialize with the same IV used during encryption

                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                using (MemoryStream ms = new MemoryStream(cipherBytes))
                {
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    using (StreamReader sr = new StreamReader(cs))
                    {
                        return sr.ReadToEnd(); // Read the decrypted text from the CryptoStream
                    }
                }
            }
        }

        public static T DeserializeFromStream<T>(string xmlMessage)
        {
            try
            {
                var serializer = new XmlSerializer(typeof(T));
                using (var reader = new StringReader(xmlMessage))
                {
                    return (T)serializer.Deserialize(reader);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during deserialization: {ex.Message}");
                return default;
            }
        }
        public static HttpContent GetSerializeXmlContent<T>(T model)
        {
            var serializer = new XmlSerializer(typeof(T));
            var writer = new StringWriter();
            serializer.Serialize(writer, model);
            HttpContent content = new StringContent(writer.ToString(), Encoding.UTF8, System.Net.Mime.MediaTypeNames.Application.Xml);
            return content;
        }


    }
}
