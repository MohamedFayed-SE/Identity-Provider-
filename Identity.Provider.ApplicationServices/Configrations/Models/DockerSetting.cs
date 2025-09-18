using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.Configrations.Models
{
    public class DockerSetting
    {
        public string CertificatePath { get; set; }
        public string CertificatePassword { get; set; }
        public int Port { get; set; }


    }
}
