using AutoMapper;
using TimeSheet.Domain;
using TimeSheet.ServiceLayer.models.projects;

namespace TimeSheet.ServiceLayer.mapper
{
    public class ProjectMappingProfile : Profile
    {
        public ProjectMappingProfile()
        {
            CreateMap<ProjectCreateDto, Project>().ForMember(d => d.Id, opt => opt.Ignore());
            CreateMap<Project, ProjectCreateDto>();
        }
    }

}
