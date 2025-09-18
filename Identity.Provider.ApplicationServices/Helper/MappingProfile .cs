using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

using Identity.Provider.ApplicationServices.DTO;
using Identity.Provider.ApplicationServices.DTO.ExtenralProviders;
using Identity.Provider.ApplicationServices.DTO.Identity;
using Identity.Provider.ApplicationServices.ViewModels;
using Identity.Provider.Core.Entities;
using Identity.Provider.Core.Entities.Identity.Client;
using Identity.Provider.Core.Entities.Identity.Scope;

namespace Identity.Provider.ApplicationServices.Helper
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            CreateMap<RegistrationUserDto, User>()
               .ForMember(s=>s.PasswordHash,d=>d.MapFrom(d=>d.Password))
                .ForMember(s => s.PinCode, d => d.MapFrom(d => d.PinCode))
                .ReverseMap();
            CreateMap<Role,RoleViewDto>()
                .ForMember(s=>s.ClientName,d=>d.MapFrom(d=>d.Client.ClientId))
                .ReverseMap();
            CreateMap<Core.Entities.Action, ActionDto>().ReverseMap();

            CreateMap<Policy, PolicyDto>().ReverseMap();
            CreateMap<User,UserCredential>()
                .ForMember(s=>s.PinCode,d=>d.MapFrom(d=>d.PinCode))
                .ReverseMap();

            CreateMap<ClientNotification,ClientNotificationDto>()
            .ForMember(dest => dest.NotificationTypeName, opt => opt.MapFrom(src => src.NotificationType.ToString()))
            .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => src.Client.ClientId))
            .ReverseMap();
            

        

            #region Identity
           

            CreateMap<Client, ClientDto>()
                 .ConvertUsing(src => src.ToClientDto());

            CreateMap<ClientDto,Client>()
              .ConvertUsing(src => src.ToEntity());


            CreateMap<ApiScope, APiScopeDto>()
                .ConvertUsing(src =>src.ToScopeDto());
            CreateMap<APiScopeDto, ApiScope>()
               .ConvertUsing(src => src.ToEntity());
            #endregion;



        }
    }
}
