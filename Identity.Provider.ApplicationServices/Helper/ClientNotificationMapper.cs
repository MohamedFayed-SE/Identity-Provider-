using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.ExtenralProviders;
using Identity.Provider.Core.Entities;

namespace Identity.Provider.ApplicationServices.Helper
{
    public static class ClientNotificationMapper
    {
        public static List<ClientNotification> ToModels(this CreateUpdateClientNotificationDto model)
        {
            var result= new List<ClientNotification>();
           // ClientNotification clientNotification =new ClientNotification();
            foreach (var notification in model.Notifications)
            {
                ClientNotification clientNotification = new ClientNotification()
                {
                    Id = notification.Id,
                    Sender = model.Sender,
                    UseArConent = notification.UseArConent,
                    ContentAr = notification.ContentAr,
                    ContentEn = notification.ContentEn,
                    isSMSConent=notification.isSMSConent,
                    ClientId = model.ClientId,
                    NotificationType = notification.NotificationType
                };
               
                result.Add(clientNotification);
            }
            return result;
        }
        public static ClientNotificationDto ToDto(this ClientNotification model)
        {
            var result = new ClientNotificationDto();
            result.Id = model.Id;
            result.Sender = model.Sender;
            result.ContentEn = model.ContentEn;
            result.ContentAr = model.ContentAr;
            result.UseArConent = model.UseArConent;
            result.ClientId = model.ClientId.Value;
            result.ClientName = model.Client.ClientId;
            
            return result;
        }

    }
}
