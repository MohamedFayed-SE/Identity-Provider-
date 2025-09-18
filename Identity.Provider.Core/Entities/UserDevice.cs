using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Common;
using Identity.Provider.Core.Entities.ValuObjects;
using Identity.Provider.Core.Interfaces;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.Core.Entities
{
    public class UserDevice: DeviceInfo
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; } 
        public User  User { get; set; }
       
       public DateTime CreatedAt { get; set; }=DateTime.UtcNow;

        public UserDevice()
        {
            
        }
        public UserDevice(string userId,DeviceInfo device)
        {
            DeviceId= device.DeviceId;
            OperatingSystem = device.OperatingSystem;
            Location= device.Location;
            UserId = userId;
        }
    }
}
