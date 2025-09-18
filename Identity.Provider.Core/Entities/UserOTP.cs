using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Entities.ValuObjects;
using Identity.Provider.Core.Interfaces;

namespace Identity.Provider.Core.Entities
{
    public class UserOTP: OTPObject
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid Id { get; set;}
       
        public string? UserId { get ; set ; }
        public User User { get; set;}
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [Required]
        public DateTime ValidTo { get; set; }
        public bool Verified { get; set; }

        public UserOTP(string userId,string otp,DateTime validTo,string generatedfor,string provider,string identifier)
            :base(otp,generatedfor,provider)
        {
            UserId = userId;
            ValidTo = validTo;
            Identifier = identifier;
           
        }
        public UserOTP(OTPObject otp,DateTime validTo)
            : base(otp.Identifier,otp.OTP,otp.Message, otp.GeneratedFor, otp.Provider)
        {
           
            ValidTo = validTo;

        }
        public UserOTP()
        {
                
        }
    }
}
