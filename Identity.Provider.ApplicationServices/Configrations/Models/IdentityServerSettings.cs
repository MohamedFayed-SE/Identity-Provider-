using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.Configrations.Models
{
    public class IdentityServerSettings
    {
        public string EncryptionKey { get; set; }
        public string EncryptionSalt { get; set; }
        public int OTPDurantionInMinuts { get; set; }
        public int NumberOfNotVerifiedOTP {  get; set; }
    }
}
