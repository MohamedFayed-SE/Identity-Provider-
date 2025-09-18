using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.DTO.Identity.Credentials;
using Identity.Provider.Core.Entities.ValuObjects;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Interfaces;
using Identity.Provider.Core.Utility;
using Microsoft.EntityFrameworkCore;
using Identity.Provider.ApplicationServices.Interfaces;
using Identity.Provider.ApplicationServices.Exceptions;
using Identity.Provider.ApplicationServices.Extensions;
using Identity.Provider.ApplicationServices.Helper;
using static Identity.Provider.Core.Utility.StringConstants;
using Identity.Provider.ApplicationServices.Interfaces.Notifications;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Microsoft.AspNetCore.Components.Routing;


namespace Identity.Provider.ApplicationServices.Services
{
    public class UserOTPService:IUserOTPService
    {
        private readonly IGenericRepository<UserOTP, int> _userOTPRepo;
        private readonly INotificationService  _notificationService;

        public UserOTPService(IGenericRepository<UserOTP, int> userOTPRepo
                              ,INotificationService notificationService
            )
        {
            _userOTPRepo = userOTPRepo;
            _notificationService = notificationService;
            
        }

        public async Task<bool> SendOTPAsync(User user, string generatedFor, string message, bool isPhone = false)
        {
            try
            {
                if (!await CanSendOTPAsync(user))
                    return false;
                var generatedOTP = await GenerateUniqueOTPAsync(user);
                string provider, sender = string.Empty;

                if (string.IsNullOrWhiteSpace(generatedOTP))
                    return false;

                var clientNotification = await _notificationService.GetClientNotificationInfo(user.ClientId.Value, generatedFor,isPhone);
                if (clientNotification != null)
                {
                    message = clientNotification.GetNotificationMessage();
                    sender = clientNotification.Sender;
                }
                else
                    sender = user.Client.ClientName;

                string notificationMessage = NotificationMessages.SetMessageParameter(message, generatedOTP);

                var notification = new DTO.ExtenralProviders.Notification(sender, user.Client.GetClientIdentifierType(), user.GetIdentifier(isPhone), notificationMessage, NotificationSubjects.OTP, isPhone);
                var notificationResult = await _notificationService.SendNotificationAsync (notification);

                if (notificationResult.Sended)
                    await SaveOTPAsync(user, new OTPObject()
                    {
                        GeneratedFor = generatedFor,
                        Identifier = user.GetIdentifier(isPhone),
                        Provider = notificationResult.Provider,
                        Message=notificationMessage,
                        OTP=generatedOTP,
                    });
                return notificationResult.Sended;
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }
        public async Task<bool> SendOTPAsync(Client client, OTPInfo otpInfo, bool isPhone = false)
        {
            try
            {
                var IdenttifierDTO = new IdentifierDto(otpInfo.Identifier);

                if (!await CanSendOTPAsync(IdenttifierDTO))
                    return false;
                var generatedOTP = await GenerateUniqueOTPAsync();

                string provider, sender = string.Empty;

                var clientNotification = await _notificationService.GetClientNotificationInfo(client.Id, otpInfo.GeneratedFor,isPhone);
                if (clientNotification != null)
                {
                    otpInfo.Message = clientNotification.GetNotificationMessage();
                    sender = clientNotification.Sender;
                }
                else
                {
                    sender = client.ClientName;
                    otpInfo.Message = NotificationMessages.OTPVerficationMessageAr;
                }


                if (string.IsNullOrWhiteSpace(generatedOTP))
                    return false;
                var clientIdentifier = client.GetClientIdentifierType();

                string message = NotificationMessages.SetMessageParameter(otpInfo.Message, generatedOTP);
                var notification = new DTO.ExtenralProviders.Notification(sender, clientIdentifier, otpInfo.Identifier, message, NotificationSubjects.OTP, isPhone);
                var notificationResult = await _notificationService.SendNotificationAsync (notification);

                if (notificationResult.Sended)
                {
                    otpInfo.Provider = notificationResult.Provider;
                    await SaveOTPAsync(new OTPObject(generatedOTP, otpInfo));
                }

                return notificationResult.Sended;
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        public async Task<bool> VerifyOTPAsync(User user, string otp, string? generatedFor = null)
        {
            UserOTP userOTP;
            List<UserOTP> userOTPList;
            if (string.IsNullOrWhiteSpace(generatedFor))
                userOTPList = await _userOTPRepo.FilterBy(s => s.UserId == user.Id && s.CreatedAt.Date == DateTime.Now.Date, orderBy: query => query.OrderByDescending(s => s.CreatedAt))
                    .ToListAsync();
            else
                userOTPList = await _userOTPRepo.FilterBy(s => s.UserId == user.Id && s.CreatedAt.Date == DateTime.Now.Date && s.GeneratedFor == generatedFor, orderBy: query => query.OrderByDescending(s => s.CreatedAt))
                    .ToListAsync();
            userOTP = userOTPList.FirstOrDefault();

            if (userOTP is null || userOTP.OTP != otp || DateTime.Now >= userOTP.ValidTo)
                return false;

            user.TwoFactorScopeExpireAt = userOTP.ValidTo;

            await VerifyAsync(userOTPList);
           // await base.UpdateAsync(user);
            return true;

        }
        public async Task<OTPVerifiedResult> VerifyIdentifierOTPAsync(User user, string otp, string? generatedFor = null)
        {
            var result=new OTPVerifiedResult();
            UserOTP userOTP;
            List<UserOTP> userOTPList;
            if (string.IsNullOrWhiteSpace(generatedFor))
                userOTPList = await _userOTPRepo.FilterBy(s => s.UserId == user.Id && s.CreatedAt.Date == DateTime.Now.Date, orderBy: query => query.OrderByDescending(s => s.CreatedAt))
                    .ToListAsync();
            else
                userOTPList = await _userOTPRepo.FilterBy(s => s.UserId == user.Id && s.CreatedAt.Date == DateTime.Now.Date && s.GeneratedFor == generatedFor, orderBy: query => query.OrderByDescending(s => s.CreatedAt))
                    .ToListAsync();
            userOTP = userOTPList.FirstOrDefault();

            if (userOTP is null || userOTP.OTP != otp || DateTime.Now >= userOTP.ValidTo)
                result.IsValid = false;
            else
            {
                result.IsValid = true;
                 if(HelperFunctions.IsValidEmail(userOTP.Identifier))
                    result.isPhone = false;
                 else
                    result.isPhone = true;
            }
            user.TwoFactorScopeExpireAt = userOTP.ValidTo;

            await VerifyAsync(userOTPList);
            // await base.UpdateAsync(user);
            return result;

        }

        public async Task<bool> VerifyOTPAsync(IdentifierOTPDto identifierOTPDto, bool isverified = false)
        {
            var UserOTPList = await GetIdentifierOTBListAsync(identifierOTPDto);
            var userOTP = UserOTPList.FirstOrDefault();
            
            if (userOTP is null || userOTP.OTP != identifierOTPDto.OTP)
                return false;

            if (!isverified)
            {
                if (DateTime.Now >= userOTP.ValidTo)
                    return false;
                else
                {
                    await VerifyAsync(UserOTPList);

                    if (HelperFunctions.IsValidEmail(userOTP.Identifier))
                        identifierOTPDto.isPhone = false;
                    else if(HelperFunctions.IsValidPhoneNumber(userOTP.Identifier))
                        identifierOTPDto.isPhone = true;

                    return true;

                }

            }
            


            return true;

        }
       public async Task<bool> IsVerfiredOTBAsync( IdentifierDto identifierDto)
        {
            var userOtpList = await GetIdentifierOTBListAsync(identifierDto);
           var userOTP= userOtpList.FirstOrDefault();
            if(!IsValidOTp(userOTP))
                return false;
            else
            return true;


        }

      
        public  string GenerateOtp()
        {
            const int otpLength = 6;
            // const string otpCharacters = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            const string otpCharacters = "0123456789";

            Random random = new Random();
            char[] otp = new char[otpLength];

            for (int i = 0; i < otpLength; i++)
            {
                otp[i] = otpCharacters[random.Next(otpCharacters.Length)];
            }

            return new string("123456");
        }
        public async Task SaveOTPAsync(User user, OTPObject otp)
        {
            int otpDuration=user.Client.GetTwoFactorExpireInMinutes();
            
            var userOtp = new UserOTP(user.Id, otp.OTP, DateTime.Now.AddMinutes(otpDuration), otp.GeneratedFor, otp.Provider,otp.Identifier);

            await _userOTPRepo.AddAsync(userOtp);
            await _userOTPRepo.SaveChangesAsync();
        }
        public async Task SaveOTPAsync(OTPObject otp)
        {
            int otpDuration = AppSettings.GetSection<IdentityServerSettings>
                (StringConstants.AppSettingsKeys.IdentityServerSettings).OTPDurantionInMinuts;
            var userOtp = new UserOTP(otp, DateTime.Now.AddMinutes(otpDuration));

            await _userOTPRepo.AddAsync(userOtp);
            await _userOTPRepo.SaveChangesAsync();
        }

        #region PrivateMethods
        private async Task<string> GenerateUniqueOTPAsync(User? user = null)
        {
            string otp;
            bool isExist = true;
            //do
            //{
            //    otp = GenerateOtp();
            //    isExist = await _userOTPRepo.IsExsistAsync(s => s.OTP == otp);
            //    //if(user !=null)
            //    //    isExist = await _userOTPRepo.IsExsistAsync(s => s.OTP == otp && DateTime.Now <= s.ValidTo && s.UserId != user.Id);
            //    //else
            //    //isExist = isExist = await _userOTPRepo.IsExsistAsync(s => s.OTP == otp && DateTime.Now <= s.ValidTo);


            //} while (isExist);
            return GenerateOtp();
        }
        
        private async Task<List<UserOTP>> GetIdentifierOTBListAsync(IdentifierDto identifierOTPDto)
        {

            var UserOTPList = await _userOTPRepo.FilterBy(s => s.CreatedAt.Date == DateTime.Now.Date
            && (identifierOTPDto.Email == s.Identifier || identifierOTPDto.PhoneNumber == s.Identifier), orderBy: query => query.OrderByDescending(s => s.CreatedAt))
                .ToListAsync();

           return UserOTPList;
        }
        private async Task VerifyAsync(List<UserOTP> userOTPList)
        {
            userOTPList.AsParallel().ForAll(s => s.Verified = true);
            _userOTPRepo.UpdateRange(userOTPList);
            await _userOTPRepo.SaveChangesAsync();
        }
        private async Task<bool> CanSendOTPAsync(IdentifierDto identifierOTPDto)
        {
           
            int notVerifiedOTPCount = await _userOTPRepo.GetCountAsync
                (s => (identifierOTPDto.Email == s.Identifier || identifierOTPDto.PhoneNumber == s.Identifier)
                && (!s.Verified && s.CreatedAt.Date == DateTime.Now.Date));

            if (notVerifiedOTPCount > AppSettings.NumberofNotVerifiedOTP)
                return false;
            else
                return true;

        }
        private async Task<bool> CanSendOTPAsync(User user)
        {
            int notVerifiedOTPCount = await _userOTPRepo.GetCountAsync(s => s.UserId == user.Id && !s.Verified && s.CreatedAt.Date == DateTime.Now.Date);
            if (notVerifiedOTPCount > AppSettings.NumberofNotVerifiedOTP)
                return false;
            else
                return true;

        }
        private bool IsValidOTp(UserOTP userOTP)
        {
            if (userOTP is null || !userOTP.Verified || DateTime.Now >= userOTP.ValidTo)
                return false;
            else
                return true;
        }
        #endregion;
    }
}

