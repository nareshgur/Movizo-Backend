using AutoMapper;
using StreamingWebAPI.Constants;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO.ApplicationUserDTOS;
using StreamingWebAPI.Models.DTO.AuthDTOS;
using StreamingWebAPI.Models.DTO.ContentDTOS;
using StreamingWebAPI.Models.DTO.NotificationDTOS;
using StreamingWebAPI.Models.DTO.PlanDTOS;
using StreamingWebAPI.Models.DTO.SupportServiceDTOS;
using StreamingWebAPI.Models.DTO.VerificationDTOS;
using StreamingWebAPI.Models.DTO.SubscriptionDTOS;

namespace StreamingWebAPI
{
    public class MappingConfig:Profile
    {
        public MappingConfig()
        {
            //user
            CreateMap<ApplicationUser, ApplicationUserDTO>().ReverseMap();
            CreateMap<ApplicationUser, ApplicationUserUpdateDTO>().ReverseMap();
            //content
            CreateMap<Content, ContentDTO>().ReverseMap();
            CreateMap<Content, ContentCreateDTO>().ReverseMap();

            //Notification
            CreateMap<Notification, NotificationDTO>().ReverseMap();
            CreateMap<Notification, NotificationUpdateDTO>().ReverseMap();

            CreateMap<NotificationCreateDTO, Notification>().ReverseMap();
            //.ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type));

            CreateMap<ApplicationUser, AuthDTO>().ReverseMap();

            //plan
            CreateMap<Plan, PlanDTO>().ReverseMap();
            CreateMap<Plan, PlanCreateDTO>().ReverseMap();
            CreateMap<Plan, PlanUpdateDTO>().ReverseMap();


            //Subscriptions
            CreateMap<Subscription, SubscriptionDTO>().ReverseMap();
            CreateMap<Subscription, SubscriptionCreateDTO>().ReverseMap();
            CreateMap<Subscription, SubscriptionUpdateDTO>().ReverseMap()
                .ForMember(dest=>dest.Id,opt=>opt.Ignore()).ReverseMap();
            CreateMap<Subscription, SubscriptionDetailsDTO>()
                  .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User.FirstName + " " + src.User.LastName))
                  .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
                  .ForMember(dest => dest.PlanTitle, opt => opt.MapFrom(src => src.Plan.Name.ToString()))
                  .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Plan.Price))
                  .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartDate))
                  .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndDate));

            CreateMap<Verification, VerificationCreateDTO>().ReverseMap();

            //support service
            CreateMap<SupportService, SupportServiceCreateDTO>().ReverseMap();
            CreateMap<SupportService, SupportServiceDTO>().ReverseMap();

        }




        
    }
}
