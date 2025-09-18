using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.Core.Entities.ValuObjects
{
    public class OTPObject:OTPInfo
    {
         
        public string OTP {  get; set; }
        public OTPObject(string otp,string genratedFor,string provideName)
            :base(genratedFor,provideName)
        {
            OTP = otp;
        }
        public OTPObject(string otp, string message,string genratedFor, string provideName)
            : base(genratedFor,message, provideName)
        {
            OTP = otp;
        }
        public OTPObject(string identifier,string otp, string message,string genratedFor, string provideName)
            : base(identifier,message,genratedFor, provideName)
        {
            OTP = otp;
        }
        public OTPObject(string otp, OTPInfo otpObject)
            : base(otpObject.Identifier, otpObject.Message, otpObject.GeneratedFor,otpObject.Provider)
        {
            OTP = otp;
        }

        public OTPObject()
        {
            
        }

    }
}
