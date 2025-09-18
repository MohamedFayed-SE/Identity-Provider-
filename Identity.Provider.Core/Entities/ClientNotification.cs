using Identity.Provider.Core.Common;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Utility;

namespace Identity.Provider.Core.Entities
{
    public class ClientNotification : BaseAuditableEntity<int, string>
    {
        public string Sender { get; set; }
        public string? ContentAr { get; set; }
        public string? ContentEn { get; set; }
        public bool UseArConent { get; set; }
        public bool isSMSConent { get; set; }
        public Enums.NotificationType NotificationType { get; set; }
        public Client? Client { get; set; }
        public int? ClientId { get; set; }

        public string GetNotificationMessage()
        {
            return UseArConent ? ContentAr : ContentEn;
        }
    }
}
