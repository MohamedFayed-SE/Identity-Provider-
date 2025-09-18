using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.Identity.Credentials
{
    public class RequestScopeOTP
    {
        [Required]
        public string ScopeName { get; set; }
       // public string UserId { get; set; }  
        public bool  IsPhone { get; set; }
    }
}
