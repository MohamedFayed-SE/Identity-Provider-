using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.DTO.ExtenralProviders;
using Identity.Provider.Core.Utility;

using Microsoft.Extensions.Logging;
using System.Xml.Serialization;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.ApplicationServices.Interfaces.Notifications;
//using Newtonsoft.Json;

namespace Identity.Provider.ApplicationServices.Services.NotificationServices
{
    public class ExternalProviderServices : IExternalProviderServices
    {
        private readonly HttpClient _httpClient;
        private ILogger<ExternalProviderServices> _logger;
        public ExternalProviderServices(HttpClient httpClient, ILogger<ExternalProviderServices> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }
        public async Task<bool> SendSMSAsync(string senderName,string phoneNumber, string message)
        {
            var smsSettings = AppSettings.SMSSettings;
            //if (smsSettings.UseVodafone)
            //    return await SendVodafoneSMSAsync(senderName, phoneNumber, message, smsSettings);
            //else
            //    return await SendOBIPSMSAsync(senderName, phoneNumber, message, smsSettings);

            return  true;

        }
        private async Task<bool> SendOBIPSMSAsync(string senderName,string phoneNumber, string message, SMSSettings SMSSettings)
        {
            try
            {
                var obipMessage = JsonSerializer.Serialize(new OBIPSMS(phoneNumber, message, senderName));
                var obipSettings = SMSSettings.OBIPProvider;
                var request = new HttpRequestMessage(HttpMethod.Post, obipSettings.ProviderUrl);
                request.Headers.Add("Authorization", obipSettings.Authorization);

                var requestBody = new StringContent(obipMessage, Encoding.UTF8, obipSettings.ContentType);

                request.Content = requestBody;
                var response = await _httpClient.SendAsync(request);
                var result = JsonSerializer.Deserialize<OBIPSMSResponse>(await response.Content.ReadAsStreamAsync());
                if (result.RequestError != null || !response.IsSuccessStatusCode)
                {
                    _logger.LogError(result.RequestError.ServiceException.Text, result.Messages);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "An error occurred in SendOBIPSMSAsync Services: {ErrorMessage}", ex.Message);
                throw ex;
            }




        }
        private async Task<bool> SendVodafoneSMSAsync(string senderName,string phoneNumber, string message, SMSSettings smssSettings)
        {
            try
            {

                SubmitSMSRequest request = new SubmitSMSRequest();
                request.SMSLists.Insert(0, new SMSListItem()
                {
                    SenderName = senderName,
                    SMSText = message,
                    ReceiverMSISDN = phoneNumber
                });
                request.SecureHash = Converter.GetSecureHash(phoneNumber, AppSettings.VodafoneProviderSetting.Sender, message);

                var content = Converter.GetSerializeXmlContent(request);

                var responseMessage = await _httpClient.PostAsync(AppSettings.VodafoneProviderSetting.ProviderUrl, content);

                if (!responseMessage.IsSuccessStatusCode)
                {
                    _logger.LogError($"Failed Vodfaon SMS To Send SMS To {phoneNumber}");
                    return false;
                }

                //var sendSMSResult = await _httpService.PostXMLAsync(client, SettingManager.VodafoneSMSSettings.SMSURL, request);
                //if (!sendSMSResult.IsSuccessStatusCode)
                //    _logger.LogError("Failed to contact SMS API");

                SubmitSMSResponse? sMSResponse = MapToSubmitSMSResponse(responseMessage);
                if (string.IsNullOrEmpty(sMSResponse?.SMSStatus))
                {
                    _logger.LogError($"Failed to SEND sms to {phoneNumber}");
                    return false;
                }


                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }
        public async Task<bool> SendEmailAsync(string senderName,string email, string subject, string htmlMessage)
        {
            var emailSettings = AppSettings.GetSection<EmailSettings>(StringConstants.AppSettingsKeys.EmailSettings);
            var smtpClient = new SmtpClient(emailSettings.SmtpServer)
            {
                Port = emailSettings.SmtpPort,
               // Credentials = new NetworkCredential(emailSettings.SmtpUser, emailSettings.SmtpPassword),
                EnableSsl = emailSettings.EnableSsl,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(emailSettings.FromEmail, senderName),
                Subject = subject,
                Body = htmlMessage,
                IsBodyHtml = true,  // You can change this to false if you don't want HTML email
            };

            mailMessage.To.Add(email);

            try
            {
                await smtpClient.SendMailAsync(mailMessage);
                return true;

            }
            catch (Exception ex)
            {
                // Handle any errors (logging, etc.)
                _logger.LogError(ex.Message);
                return false;
            }
        }

        private SubmitSMSResponse? MapToSubmitSMSResponse(HttpResponseMessage sendSMSResult)
        {
            string responseData = sendSMSResult.Content.ReadAsStringAsync().Result;
            XmlSerializer responseSerializer = new XmlSerializer(typeof(SubmitSMSResponse));
            StringReader stringReader = new StringReader(responseData);
            SubmitSMSResponse? sMSResponse = responseSerializer.Deserialize(stringReader) as SubmitSMSResponse;
            return sMSResponse;
        }

    }
}
