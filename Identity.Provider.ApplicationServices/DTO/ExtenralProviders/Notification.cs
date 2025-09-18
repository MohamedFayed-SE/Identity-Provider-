using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.Core.Utility;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.DTO.ExtenralProviders
{
    public class Notification
    {
        public ClientIdentifier IdentifierType { get; set; }
        public string Identifier { get; set; } // mail or phone number 

        public string Message { get; set; }
        public string Subject { get; set; } 

        public bool? IsPhone { get; set; }
        public string SenderName { get; set; }

        public Notification()
        {
            
        }

        public Notification(string senderName,ClientIdentifier identifierType,string identifier,string message,string subject,bool isPhone)
        {
            SenderName = senderName;
            IdentifierType = identifierType;
            Identifier = identifier;
            Message = message;
            Subject = subject;
            IsPhone = isPhone;
            
        }
    }
}
