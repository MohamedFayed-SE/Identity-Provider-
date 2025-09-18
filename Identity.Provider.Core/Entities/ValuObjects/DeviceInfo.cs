using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.Core.Entities.ValuObjects
{

    public class DeviceInfo
    {
        public string? DeviceId { get; set; }
        public string? OperatingSystem { get; set; }
        public string? Location { get; set; }
        public DeviceInfo(string deviceId, string operatingSystem, string location)
        {
            DeviceId = deviceId;
            OperatingSystem = operatingSystem;
            Location = location;
        }
        public DeviceInfo(string deviceId, string operatingSystem)
        {
            DeviceId = deviceId;
            OperatingSystem = operatingSystem;
           
        }
        public DeviceInfo()
        {

        }
    }
}
