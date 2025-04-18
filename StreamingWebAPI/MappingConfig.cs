using AutoMapper;
using StreamingWebAPI.Models;
using StreamingWebAPI.Models.DTO;

namespace StreamingWebAPI
{
    public class MappingConfig:Profile
    {
        public MappingConfig()
        {
            CreateMap<User, UserDTO>().ReverseMap();
            CreateMap<Content, ContentDTO>().ReverseMap();
        }
    }
}
