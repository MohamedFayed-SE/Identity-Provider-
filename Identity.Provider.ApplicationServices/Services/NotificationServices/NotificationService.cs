using AutoMapper;
using Identity.Provider.ApplicationServices.Configrations;
using Identity.Provider.ApplicationServices.Customizations;
using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.ExtenralProviders;
using Identity.Provider.ApplicationServices.DTO.Responses;
using Identity.Provider.ApplicationServices.Extensions;
using Identity.Provider.ApplicationServices.Helper;
using Identity.Provider.ApplicationServices.Interfaces.Notifications;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Interfaces;
using Identity.Provider.Core.Utility;
using static Identity.Provider.Core.Utility.Enums;
using static Identity.Provider.Core.Utility.StringConstants;

namespace Identity.Provider.ApplicationServices.Services.LookupsServices
{
    public class NotificationService : BaseService<ClientNotification, ClientNotificationDto, int>
        , INotificationService
    {
        private readonly IGenericRepository<ClientNotification, int> _notificationService;
        private readonly IExternalProviderServices _externalProviderServices;
        private readonly IMapper _mapper;

        public NotificationService(IGenericRepository<ClientNotification, int> notificationService
            , IMapper _mapper
            
            , IExternalProviderServices externalProviderServices)
            : base(notificationService, _mapper)
        {
            _mapper = _mapper;
            _notificationService = notificationService;
            _externalProviderServices = externalProviderServices;
         
        }

        public override async Task<ServiceResponse<IEnumerable<ClientNotificationDto>>> GetAllAsync()
        {
            var includesList = new List<string>() { "Client" };
          
                return await base.GetAllAsync(includesList);
        }
        public async Task<ServiceResponse<CreateUpdateClientNotificationDto>> AddNotitifactionsAsync(CreateUpdateClientNotificationDto model)
        {
            var entities = model.ToModels();
            await _notificationService.AddRangeAsync(entities);
            await _notificationService.SaveChangesAsync();

            return new SuccessServiceResponse<CreateUpdateClientNotificationDto>(model);
        }
        public NotificationType GetNotificationType(string generatedFor)
        {
            switch (generatedFor)
            {
                case StringConstants.NotificationMessages.GeneratedForRegistration:
                    return NotificationType.Registration;
                case StringConstants.NotificationMessages.GeneratedForDeviceBinding:
                    return NotificationType.DeviceBinding;
                case StringConstants.NotificationMessages.GeneratedResetCredential:
                    return NotificationType.ResetCredentila;
                default:
                    return NotificationType.Default;
            }
        }
        public async Task<bool> SendDefualtCredentialNotificationAsync(Client client, string identitifer, string credential, bool isPhone)
        {
            string message, sender = string.Empty;


            message = NotificationMessages.SetMessageParameter(NotificationMessages.DefaultCredentialArMessage, credential);
            var clientNotification = await FirstOrDefaultEntityAsync(s => s.ClientId == client.Id &&
            s.NotificationType == NotificationType.DefaultCredential
            && s.isSMSConent == isPhone);
            if (clientNotification != null)
            {
                var notificationMessage = clientNotification.GetNotificationMessage();
                message = NotificationMessages.SetMessageParameter(notificationMessage, credential);
                sender = clientNotification.Sender;
            }
            else
                sender = client.ClientName;


            var notification = new DTO.ExtenralProviders.Notification(sender, client.GetClientIdentifierType(), identitifer, message, NotificationSubjects.DefaultPassword, isPhone);
            var result = await SendNotificationAsync(notification);
            return result.Sended;
        }
        public async Task<ClientNotification> GetClientNotificationInfo(int clientId,string generatedFor,bool isPhone)
        {
            var notificationType = GetNotificationType(generatedFor);

            var clientNotification = await base.FirstOrDefaultEntityAsync(s => s.ClientId ==clientId && s.NotificationType == notificationType);
            if (clientNotification != null)
            {
                return clientNotification;
            }
            else
               return null;
        }
        public async Task<NotificationResult> SendNotificationAsync(DTO.ExtenralProviders.Notification notification)
        {
            var sended = false;
            var provider = string.Empty;

            switch (notification.IdentifierType)
            {
                case ClientIdentifier.Email:
                    sended = await _externalProviderServices.SendEmailAsync(notification.SenderName, notification.Identifier, notification.Subject, notification.Message);
                    provider = notification.Identifier;
                    break;
                case Enums.ClientIdentifier.PhoneNumber:
                    sended = await _externalProviderServices.SendSMSAsync(notification.SenderName, notification.Identifier, notification.Message);
                    provider = GetSMSPovider();
                    break;
                case Enums.ClientIdentifier.EmailAndPhoneNumber:
                    if (notification.IsPhone.Value)
                    {
                        sended = await _externalProviderServices.SendSMSAsync(notification.SenderName, notification.Identifier, notification.Message);
                        provider = GetSMSPovider();
                    }
                    else
                    {
                        sended = await _externalProviderServices.SendEmailAsync(notification.SenderName, notification.Identifier, notification.Subject, notification.Message);
                        provider = notification.Identifier;
                    }

                    break;
                default:
                    throw new Exception("Invalid Idenfitifier");
            }
            var result = new NotificationResult(sended, provider);
            return result;
        }


        private string GetSMSPovider()
        {
            return AppSettings.SMSSettings.UseVodafone ? StringConstants.NotificationMessages.Providers.Vodafone :
                StringConstants.NotificationMessages.Providers.OBIP;
        }
       
        //public async Task<ServiceResponse<CreateUpdateClientNotificationDto>> UpdateNotitifactions(CreateUpdateClientNotificationDto model)
        //{
        //    var entities = model.ToModels();
        //    await _notificationService.UpdateAsync(entities);
        //    await _notificationService.SaveChangesAsync();

        //    return new SuccessServiceResponse<CreateUpdateClientNotificationDto>(model);
        //}




    }
}
