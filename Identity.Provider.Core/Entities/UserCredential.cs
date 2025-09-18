using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.Core.Entities
{
    public class UserCredential
    {
        public long Id { get; set; }    
        public string UserId { get; set; }
        public User User { get; set; }
        public string? Password { get; set; }
        public string? PinCode { get; set; }
        public DateTime CreatedAt { get; set; }=DateTime.Now;

       


    }
}
