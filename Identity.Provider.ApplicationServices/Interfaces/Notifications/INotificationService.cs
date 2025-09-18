using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.ExtenralProviders;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;
using static Identity.Provider.Core.Utility.Enums;

namespace Identity.Provider.ApplicationServices.Interfaces.Notifications
{
    public interface INotificationService : IBaseServices<ClientNotification, ClientNotificationDto, int>
    {
        Task<ServiceResponse<CreateUpdateClientNotificationDto>> AddNotitifactionsAsync(CreateUpdateClientNotificationDto model);

        public NotificationType GetNotificationType(string generatedFor);
        Task<ClientNotification> GetClientNotificationInfo(int clientId, string generatedFor,bool isPhone);
        Task<NotificationResult> SendNotificationAsync(DTO.ExtenralProviders.Notification notification);
        Task<bool> SendDefualtCredentialNotificationAsync(Client client, string identitifer, string credential, bool isPhone);



    }
}
