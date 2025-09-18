using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.ValidationAttributes;
using Identity.Provider.Core.Utility;

namespace Identity.Provider.ApplicationServices.DTO
{
    public class ClientNotificationDto:NotificationInfo
    {

        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string NotificationTypeName { get; set; }
        [Required]
        public string Sender { get; set; }
    }
    public class CreateUpdateClientNotificationDto
        {
        public List<NotificationInfo> Notifications { get; set; }
        [Required]
        public string Sender { get; set; }
        public int ClientId { get; set; }
    }
    public class NotificationInfo
    {
        public int Id { get; set; }
       
        [RequiredIf("UseArConent", true, ErrorMessage = "Ar Content Is Required")]
       // [RegularExpression(@"^[\u0600-\u06FF\u0660-\u0669\u0030-\u0039\s{}.,،؛:؟!()\[\]«»\-]*$", ErrorMessage = "Invalid Format For ContentAr")]



        public string? ContentAr { get; set; }
        [RequiredIf("UseArConent", false, ErrorMessage = "En Content Is Required")]
        //[RegularExpression(@"^[\u0600-\u06FFa-zA-Z0-9 _\-{}\.\s]*$", ErrorMessage = "Invalid Format For ContentEn")]
        public string? ContentEn { get; set; }
        public bool UseArConent { get; set; }
        public bool isSMSConent { get; set; }
        [Required]
        public Enums.NotificationType NotificationType { get; set; }
    }
   
}
