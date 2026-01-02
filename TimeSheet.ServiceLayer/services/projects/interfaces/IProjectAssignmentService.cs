using TimeSheet.ServiceLayer.models;

namespace TimeSheet.ServiceLayer.services.projects.interfaces
{
    public interface IProjectAssignmentService
    {
        Task AssignAsync(ProjectAssignmentRequestDto dto);
        Task DeleteAssignmentAsync(Guid Id);
        Task<List<ProjectAssignmentResponseDto>> GetAllAsync();
        Task<List<ProjectAssignmentResponseDto>> GetProjectsAssignedToEmployee(Guid id);
    }

}
