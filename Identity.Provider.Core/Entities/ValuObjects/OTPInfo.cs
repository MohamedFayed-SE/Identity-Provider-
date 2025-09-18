using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.Core.Entities.ValuObjects
{
    public class OTPInfo
    {
        
        public string GeneratedFor { get; set; }
        [Required]
        public string Provider { get; set; }
        [NotMapped]
        public string Message { get; set; }
        public string? Identifier { get; set; }
        public OTPInfo()
        {
                
        }
        public OTPInfo(string genratedFor,string provider)
        {
            GeneratedFor = genratedFor;
             Provider = provider;
        }
        public OTPInfo(string message, string genratedFor, string provider)
        {
            GeneratedFor = genratedFor;
            Provider = provider;
            Message = message;
           
        }
        public OTPInfo(string identifier, string message,string genratedFor, string provider)
        {
            GeneratedFor = genratedFor;
            Provider = provider;
            Message = message;
            Identifier = identifier;
        }
    }
}
