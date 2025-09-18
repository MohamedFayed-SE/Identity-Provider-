using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Identity.Provider.ApplicationServices.DTO.ExtenralProviders
{
    public class OBIPSMSResponse
    {
        [JsonPropertyName("messages")]
        public List<OBIPMessageResponse> Messages { get; set; }

        [JsonPropertyName("requestError")]
        public RequestError RequestError { get; set; }
    }
    public class OBIPMessageResponse
    {
        [JsonPropertyName("messageId")]
        public string MessageId { get; set; }

        [JsonPropertyName("status")]
        public OBIPStatus Status { get; set; }
        [JsonPropertyName("to")]
        public string To { get; set; }

    }
    public class OBIPStatus
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("description")]
        public string Description { get; set; }
        [JsonPropertyName("groupId")]
        public int GroupId { get; set; }
        [JsonPropertyName("groupName")]
        public string GroupName { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class RequestError
    {
        [JsonPropertyName("serviceException")]
        public ServiceException ServiceException { get; set; }
    }
    public class ServiceException
    {
        [JsonPropertyName("messageId")]
        public string MessageId { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }

        [JsonPropertyName("validationErrors")]
        public ValidationErrors ValidationErrors { get; set; }
    }
    public class ValidationErrors
    {
        [JsonPropertyName("messages")]
        public List<string> Messages { get; set; }
    }






}
