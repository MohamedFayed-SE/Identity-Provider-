using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.Configrations.Models
{
    public class VodafoneProvider : ExternalProviderRequest
    {
        public string SecretKey {  get; set; }
        public string Sender { get; set; }
        public string AccountID { get; set; }
        public string Password {  get; set; }


    }
}
