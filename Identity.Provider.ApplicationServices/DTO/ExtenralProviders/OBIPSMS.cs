using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Identity.Client;

namespace Identity.Provider.ApplicationServices.DTO.ExtenralProviders
{
    public class OBIPSMS
    {
        [JsonPropertyName("messages")]

        public List<OBIPMessage> Messages { get; set; } = new List<OBIPMessage>();

        public OBIPSMS(string to, string message,string senderName)
        {

            Messages.Add(new OBIPMessage(message, to,senderName));
        }
    }

    public class Destination
    {
        [JsonPropertyName("to")]

        public string To { get; set; }
        public Destination()
        {
            To = "002" + To;
        }
        public Destination(string phoneNumber)
        {
            To = "002" + phoneNumber;
        }

    }

    public class OBIPMessage
    {
        [JsonPropertyName("destinations")]
        public List<Destination> Destinations { get; set; } = new List<Destination>();
       
        [JsonPropertyName("from")]
        [JsonInclude]
        private string From { get; set; } = "ValU";
        [JsonPropertyName("text")]
        public string Text { get; set; }

        public OBIPMessage(string message, string to,string senderName)
        {
            Destinations.Add(new Destination(to));
            Text = message;
            From = senderName;
        }
    }

    
}
