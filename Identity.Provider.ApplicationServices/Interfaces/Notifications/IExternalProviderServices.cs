using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.Configrations.Models;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.DTO.ExtenralProviders;
using Identity.Provider.Core.Utility;

namespace Identity.Provider.ApplicationServices.Interfaces.Notifications
{
    public interface IExternalProviderServices
    {
        Task<bool> SendSMSAsync(string senderName,string phoneNumber, string message);
        Task<bool> SendEmailAsync(string senderName,string email, string subject, string htmlMessage);

    }
}
