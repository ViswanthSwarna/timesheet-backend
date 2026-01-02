using AutoMapper;
using TimeSheet.Domain;
using TimeSheet.ServiceLayer.models;

namespace TimeSheet.ServiceLayer.mapper
{
    public class AssignmentMappingProfile : Profile
    {
        public AssignmentMappingProfile()
        {
            CreateMap<ProjectAssignmentRequestDto, ProjectAssignment>();

            CreateMap<ProjectAssignment, ProjectAssignmentResponseDto>()
                .ForMember(d => d.EmployeeName,
                    o => o.MapFrom(s => s.User.Name))
                .ForMember(d => d.ProjectName,
                    o => o.MapFrom(s => s.Project.ProjectName))
                .ForMember(d => d.ProjectCode,
                    o => o.MapFrom(s => s.Project.ProjectCode))
                .ForMember(d => d.ProjectId,
                    o => o.MapFrom(s => s.ProjectId));
        }
    }

}
