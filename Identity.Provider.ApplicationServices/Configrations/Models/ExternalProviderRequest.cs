using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.Configrations.Models
{
    public class ExternalProviderRequest
    {
        public string ContentType { get; set; }
        public string ProviderUrl { get; set; }
    }
}
