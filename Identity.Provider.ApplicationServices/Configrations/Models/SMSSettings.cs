using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.Configrations.Models
{
    public class SMSSettings
    {
        public  bool UseVodafone { get; set; }
        public VodafoneProvider VodafoneProvider { get; set; }
        public OBIPProvider OBIPProvider { get; set; } 
    }
}
