using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Configrations.Models;

namespace Identity.Provider.ApplicationServices.DTO.ExtenralProviders
{
    //[XmlRoot("SubmitSMSRequest", Namespace = "http://www.edafa.com/web2sms/sms/model/")]
    [Serializable]
    public class SubmitSMSRequest
    {
        
            public string? AccountId = AppSettings.VodafoneProviderSetting.AccountID;
            public string? Password = AppSettings.VodafoneProviderSetting.Password;
            public string? SecureHash;

            [XmlElement("SMSList")]
            public List<SMSListItem> SMSLists = new List<SMSListItem>();
     }
        [Serializable]

        public class SMSListItem
        {
            public string? SenderName;
            public string? ReceiverMSISDN;
            public string? SMSText;
        }

        [Serializable]
        [XmlRoot(Namespace = "http://www.edafa.com/web2sms/sms/model/")]
        public class SubmitSMSResponse
        {
            [XmlElement("SMSStatus")]
            public string? SMSStatus { get; set; }
            [XmlElement("ResultStatus")]
            public string? ResultStatus { get; set; }
            [XmlElement("Description")]
            public string? Description { get; set; }
        }

        public class SenderInfo
        {
            public string? SenderName { get; set; } = AppSettings.VodafoneProviderSetting.Sender;
            public string? Message { get; set; }
            public string? MobileNumber { get; set; }
        }

    }




