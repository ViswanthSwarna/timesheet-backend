using TimeSheet.ServiceLayer.models.projects;

namespace TimeSheet.ServiceLayer.services.projects.interfaces
{
    public interface IProjectService
    {
        Task<ProjectCreateDto> CreateAsync(ProjectCreateDto dto);
        Task<ProjectCreateDto> UpdateAsync(Guid id, ProjectCreateDto dto);
        Task SetActiveAsync(Guid id, bool isActive);
        Task DeleteAsync(Guid id);
        Task<ProjectCreateDto> GetByIdAsync(Guid id);
        Task<List<ProjectCreateDto>> GetAllAsync();
        Task<List<ProjectCreateDto>> GetAssignedProjectsAsync(Guid id);
    }

}
