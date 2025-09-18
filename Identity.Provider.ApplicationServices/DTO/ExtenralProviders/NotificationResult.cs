using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.ExtenralProviders
{
    public class NotificationResult
    {
        public bool Sended { get; set; }
        public string Provider { get; set; }

        public NotificationResult(bool sended,string provider)
        {
            Sended = sended;
            Provider = provider;
        }
        public NotificationResult()
        {
            
        }
    }
}
