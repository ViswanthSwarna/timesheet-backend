using AutoMapper;
using TimeSheet.ServiceLayer.models.authentication;

namespace TimeSheet.ServiceLayer.mapper
{
    public class AuthMappingProfile : Profile
    {
        public AuthMappingProfile()
        {
            CreateMap<SignUpRequestDto, User>();
        }
    }

}
