using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.Core.Entities.ValuObjects
{
    public class DeviceBinding:DeviceInfo
    {
        public string OTP {  get; set; }
        public DeviceBinding(string devicedId,string operatingSystem,string location,string otp) 
            :base(devicedId,operatingSystem,location)
        { 
            OTP=otp;
        }
        public DeviceBinding(string devicedId, string operatingSystem, string otp)
            : base(devicedId, operatingSystem)
        {
            OTP = otp;
        }
    }
}
