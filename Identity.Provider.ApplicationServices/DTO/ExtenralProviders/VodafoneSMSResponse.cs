using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Identity.Provider.ApplicationServices.DTO.ExtenralProviders
{
    [XmlRoot("SubmitSMSResponse", Namespace = "http://www.edafa.com/web2sms/sms/model/")]
    public class VodafoneSMSResponse
    {
        [XmlElement("ResultStatus")]
        public string ResultStatus { get; set; }

        [XmlElement("Description")]
        public string Description { get; set; }
        //[XmlElement("SMSStatus")]
        //public string SMSStatus { get; set; }


    }
}
