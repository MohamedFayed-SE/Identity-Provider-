using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.ValuObjects;
using Identity.Provider.Core.Interfaces;
using Identity.Provider.Core.Utility;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Microsoft.EntityFrameworkCore;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.ApplicationServices.DTO.Responses;


namespace Identity.Provider.ApplicationServices.Interfaces
{
    public interface IUserOTPService
    {
        Task<bool> SendOTPAsync(User user, string generatedFor, string message, bool isPhone = false);
        Task<bool> SendOTPAsync(Client client, OTPInfo otpInfo, bool isPhone = false);
        /// <summary>
        ///  should Update User After It to set exipration date to user
        /// </summary>
        /// <param name="user"></param>
        /// <param name="otp"></param>
        /// <param name="generatedFor"></param>
        /// <returns></returns>
        Task<bool> VerifyOTPAsync(User user, string otp, string? generatedFor = null);
        Task<bool> VerifyOTPAsync(IdentifierOTPDto identifierOTPDto, bool isverified = false);
        /// <summary>
        ///  check by identifier if user have verfired the otb for requested action or not 
        /// </summary>
        /// <param name="identifierDto"></param>
        /// <returns></returns>
        Task<bool> IsVerfiredOTBAsync(IdentifierDto identifierDto);
         string GenerateOtp();
        Task SaveOTPAsync(User user, OTPObject otp);
        Task SaveOTPAsync(OTPObject otp);
        /// <summary>
        ///  verfind OTP that Generated For verification Identifiers
        /// </summary>
        /// <param name="user"></param>
        /// <param name="otp"></param>
        /// <param name="generatedFor"></param>
        /// <returns></returns>
        Task<OTPVerifiedResult> VerifyIdentifierOTPAsync(User user, string otp, string? generatedFor = null);


    }
}
