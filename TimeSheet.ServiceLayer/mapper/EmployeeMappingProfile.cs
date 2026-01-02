using AutoMapper;
using TimeSheet.ServiceLayer.models.employee;

namespace TimeSheet.ServiceLayer.mapper
{
    public class EmployeeMappingProfile : Profile
    {
        public EmployeeMappingProfile()
        {
            CreateMap<User, EmployeeResponseDto>();
        }
    }

}
